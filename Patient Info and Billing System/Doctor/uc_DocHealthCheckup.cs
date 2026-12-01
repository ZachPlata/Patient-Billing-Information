using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Doctor
{
    public partial class uc_DocHealthCheckUp : UserControl
    {
        string connstring = "server=localhost; database=metro_care_db; uid=root";

        public string currentDoctorID = "";
        public string currentDoctorName = "";

        // sinet ng doctor dashboard para ma pre-select ung appointment sa queue
        public int PreSelectAppointmentId = 0;

        // checkup record saved event after ma successfully ma save ung checkup record, para ma refresh ung dashboard queue
        public Action OnCheckupSaved;

        int selectedAppointmentId = 0;
        string selectedPatientId = "";
        string selectedComplaint = "";

        bool hasVitals = false;
        string selectedBP = "";
        int selectedPulse = 0;
        decimal selectedTemp = 0;
        decimal selectedWeight = 0;

        public uc_DocHealthCheckUp()
        {
            InitializeComponent();
        }

        private void DocHealthCheckUp_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentDoctorID))
            {
                MessageBox.Show("No logged-in doctor was found. Please sign in again.", "Missing Doctor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Enabled = false;
                return;
            }

            setupGridColumns();
            loadCatalogs();
            clearFields();
            loaddata();

            // If the dashboard pre-selected an appointment, auto-select it in the queue
            if (PreSelectAppointmentId != 0)
            {
                for (int i = 0; i < dgvQueue.Rows.Count; i++)
                {
                    var cellVal = dgvQueue.Rows[i].Cells["appointment_id"].Value;
                    if (cellVal != null && Convert.ToInt32(cellVal) == PreSelectAppointmentId)
                    {
                        dgvQueue.Rows[i].Selected = true;
                        dgvQueue_CellClick(dgvQueue, new DataGridViewCellEventArgs(0, i));
                        break;
                    }
                }
            }
        }

        void setupGridColumns()
        {
            dataGridView2.AllowUserToAddRows = false;
            if (dataGridView2.Columns.Count == 0)
            {
                dataGridView2.Columns.Add("Medicine", "Medicine");
                dataGridView2.Columns.Add("Dosage", "Dosage Unit");
                dataGridView2.Columns.Add("Frequency", "Frequency");
                dataGridView2.Columns.Add("Duration", "Duration");
                dataGridView2.Columns.Add("Instruction", "Instruction");
                dataGridView2.Columns.Add("MedicineCode", "Medicine Code");
                dataGridView2.Columns["MedicineCode"].Visible = false;
            }

            dataGridView3.AllowUserToAddRows = false;
            if (dataGridView3.Columns.Count == 0)
            {
                dataGridView3.Columns.Add("TestName", "Diagnostic Test");
                dataGridView3.Columns.Add("Urgency", "Urgency");
                dataGridView3.Columns.Add("Indication", "Clinical Indication");
                dataGridView3.Columns.Add("TestCode", "Test Code");
                dataGridView3.Columns["TestCode"].Visible = false;
            }
        }

        void loadCatalogs()
        {
            MySqlConnection conn = new MySqlConnection(connstring);

            try
            {
                conn.Open();

                MySqlCommand cmdMed = new MySqlCommand();
                cmdMed.CommandText = "SELECT medicine_code, name, dosage_unit FROM MedicineCatalog WHERE is_active = 1 ORDER BY name";
                cmdMed.Connection = conn;
                MySqlDataAdapter daMed = new MySqlDataAdapter();
                daMed.SelectCommand = cmdMed;
                DataTable dtMed = new DataTable();
                daMed.Fill(dtMed);

                MySqlCommand cmdLab = new MySqlCommand();
                cmdLab.CommandText = "SELECT test_code, test_name FROM LabTestCatalog WHERE is_active = 1 ORDER BY test_name";
                cmdLab.Connection = conn;
                MySqlDataAdapter daLab = new MySqlDataAdapter();
                daLab.SelectCommand = cmdLab;
                DataTable dtLab = new DataTable();
                daLab.Fill(dtLab);

                comboBox1.DataSource = dtMed;
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "medicine_code";
                comboBox1.SelectedIndex = -1;

                comboBox4.DataSource = dtLab;
                comboBox4.DisplayMember = "test_name";
                comboBox4.ValueMember = "test_code";
                comboBox4.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading catalogs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 0)
            {
                return;
            }

            DataRowView row = comboBox1.SelectedItem as DataRowView;
            if (row != null)
            {
                textBox1.Text = row["dosage_unit"].ToString();
            }
        }

        void loaddata()
        {
            if (string.IsNullOrEmpty(currentDoctorID))
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataAdapter da = new MySqlDataAdapter();
            DataSet ds = new DataSet();

            try
            {
                conn.Open();

                cmd.CommandText = "SELECT a.appointment_id, a.patient_id, p.full_name, a.reason, a.scheduled_time " +
                                  "FROM Appointments a INNER JOIN Patients p ON a.patient_id = p.patient_id " +
                                  "WHERE a.status = 'Scheduled' AND a.scheduled_date = CURDATE() AND a.doctor_id = @did " +
                                  "AND (p.full_name LIKE @search OR p.patient_id LIKE @search) " +
                                  "ORDER BY a.scheduled_time ASC, a.appointment_id ASC";
                cmd.Connection = conn;
                cmd.Parameters.AddWithValue("@did", currentDoctorID);
                cmd.Parameters.AddWithValue("@search", "%" + searchText.Text.Trim() + "%");

                da.SelectCommand = cmd;
                da.Fill(ds, "queue");

                dgvQueue.DataSource = ds;
                dgvQueue.DataMember = "queue";
                dgvQueue.Columns["appointment_id"].Visible = false;
                dgvQueue.Columns["patient_id"].HeaderText = "Patient ID";
                dgvQueue.Columns["full_name"].HeaderText = "Patient Name";
                dgvQueue.Columns["reason"].HeaderText = "Complaint";
                dgvQueue.Columns["scheduled_time"].HeaderText = "Time";

                dgvQueue.ClearSelection();
                for (int i = 0; i < dgvQueue.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dgvQueue.Rows[i].Cells["appointment_id"].Value) == selectedAppointmentId)
                    {
                        dgvQueue.Rows[i].Selected = true;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            loaddata();
        }

        private void dgvQueue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                int newAppointmentId = Convert.ToInt32(dgvQueue.Rows[e.RowIndex].Cells["appointment_id"].Value);

                if (newAppointmentId == selectedAppointmentId)
                {
                    return;
                }

                if (selectedAppointmentId != 0 && (!string.IsNullOrEmpty(textBox2.Text.Trim()) || !string.IsNullOrEmpty(textBox5.Text.Trim())))
                {
                    DialogResult answer = MessageBox.Show("Discard the current unsaved consultation and switch patient?", "Switch Patient", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (answer == DialogResult.No)
                    {
                        return;
                    }
                }

                clearFields();
                selectedAppointmentId = newAppointmentId;
                selectedPatientId = dgvQueue.Rows[e.RowIndex].Cells["patient_id"].Value.ToString();
                selectedComplaint = dgvQueue.Rows[e.RowIndex].Cells["reason"].Value.ToString();

                loadPatientDetails(selectedPatientId);
                logPatientAccess(selectedPatientId, "Opened patient for consultation");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting patient: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void loadPatientDetails(string patientId)
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader reader;

            try
            {
                conn.Open();

                cmd.CommandText = "SELECT full_name, date_of_birth, gender, blood_type, allergies FROM Patients WHERE patient_id = @pid";
                cmd.Connection = conn;
                cmd.Parameters.AddWithValue("@pid", patientId);

                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    DateTime dob = Convert.ToDateTime(reader["date_of_birth"]);
                    int age = DateTime.Now.Year - dob.Year;
                    if (dob.Date > DateTime.Now.AddYears(-age).Date)
                    {
                        age--;
                    }

                    label1.Text = reader["full_name"].ToString();
                    patientidLabel.Text = patientId;
                    genderLabel.Text = reader["gender"].ToString();
                    ageLabel.Text = age.ToString();
                    btLabel.Text = reader["blood_type"].ToString();
                    label22.Text = reader["allergies"].ToString();
                }
                reader.Close();

                MySqlCommand vitalsCmd = new MySqlCommand();
                vitalsCmd.CommandText = "SELECT blood_pressure, pulse_rate, temperature, weight_kg FROM PatientVitalsHistory " +
                                        "WHERE patient_id = @pid ORDER BY recorded_at DESC, vital_id DESC LIMIT 1";
                vitalsCmd.Connection = conn;
                vitalsCmd.Parameters.AddWithValue("@pid", patientId);

                MySqlDataReader vitalsReader = vitalsCmd.ExecuteReader();
                if (vitalsReader.Read())
                {
                    selectedBP = vitalsReader["blood_pressure"].ToString();
                    selectedPulse = Convert.ToInt32(vitalsReader["pulse_rate"]);
                    selectedTemp = Convert.ToDecimal(vitalsReader["temperature"]);
                    selectedWeight = Convert.ToDecimal(vitalsReader["weight_kg"]);
                    hasVitals = true;

                    bpLabel.Text = selectedBP;
                    prLabel.Text = selectedPulse + " bpm";
                    weightLabel.Text = selectedWeight + " kg";
                }
                vitalsReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patient details: " + ex.Message, "Database Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        void logPatientAccess(string patientId, string action)
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.CommandText = "INSERT INTO PatientAccessLogs (staff_id, patient_id, action_taken) VALUES (@sid, @pid, @action)";
                cmd.Connection = conn;
                cmd.Parameters.AddWithValue("@sid", currentDoctorID);
                cmd.Parameters.AddWithValue("@pid", patientId);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logging access: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.Text.Trim()))
            {
                errorProvider1.SetError(comboBox1, "Please select or enter a medicine.");
                return;
            }
            errorProvider1.SetError(comboBox1, "");

            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                errorProvider1.SetError(textBox1, "Please enter the dosage.");
                return;
            }
            errorProvider1.SetError(textBox1, "");

            if (string.IsNullOrEmpty(comboBox2.Text.Trim()))
            {
                errorProvider1.SetError(comboBox2, "Please select the frequency.");
                return;
            }
            errorProvider1.SetError(comboBox2, "");

            if (string.IsNullOrEmpty(textBox6.Text.Trim()))
            {
                errorProvider1.SetError(textBox6, "Please enter the duration.");
                return;
            }
            errorProvider1.SetError(textBox6, "");

            string medicineCode = "";
            if (comboBox1.SelectedIndex >= 0)
            {
                medicineCode = comboBox1.SelectedValue.ToString();
            }

            dataGridView2.Rows.Add(
                comboBox1.Text.Trim(),
                textBox1.Text.Trim(),
                comboBox2.Text.Trim(),
                textBox6.Text.Trim(),
                textBox7.Text.Trim(),
                medicineCode
            );

            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            textBox1.Clear();
            comboBox2.SelectedIndex = -1;
            textBox6.Clear();
            textBox7.Clear();
            comboBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedIndex < 0)
            {
                errorProvider1.SetError(comboBox4, "Please select a diagnostic test.");
                return;
            }
            errorProvider1.SetError(comboBox4, "");

            string urgency = comboBox3.Text.Trim();
            if (string.IsNullOrEmpty(urgency))
            {
                urgency = "Routine";
            }

            dataGridView3.Rows.Add(
                comboBox4.Text.Trim(),
                urgency,
                textBox8.Text.Trim(),
                comboBox4.SelectedValue.ToString()
            );

            comboBox4.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox8.Clear();
            comboBox4.Focus();
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Remove this medicine from the prescription?", "Remove Medicine",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                dataGridView2.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void dataGridView3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Remove this laboratory request?", "Remove Lab Request",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                dataGridView3.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPatientId))
            {
                MessageBox.Show("Please select a patient from the consultation queue.", "No Patient Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!hasVitals)
            {
                MessageBox.Show("No vitals were found for this patient. Please ask the nurse to record the vitals first.", "Missing Vitals",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // textBox5 is Observations (mapped to HealthCheckups.final_diagnosis)
            if (string.IsNullOrEmpty(textBox5.Text.Trim()))
            {
                errorProvider1.SetError(textBox5, "Please enter the final diagnosis.");
                return;
            }
            errorProvider1.SetError(textBox5, "");

            DialogResult answer = MessageBox.Show("Do you want to save records?", "Saving Records",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.No)
            {
                return;
            }

            string checkupId = "CHK" + DateTime.Now.ToString("yyyyMMddHHmmss");

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlTransaction trans = null;

            try
            {
                conn.Open();
                trans = conn.BeginTransaction();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "INSERT INTO HealthCheckups (checkup_id, patient_id, doctor_id, blood_pressure, pulse_rate, temperature, weight_kg, " +
                                  "chief_complaint, subjective_symptoms, objective_findings, final_diagnosis, clinical_notes) " +
                                  "VALUES (@cid, @pid, @did, @bp, @pulse, @temp, @weight, @complaint, @symptoms, @findings, @diagnosis, @notes)";
                cmd.Connection = conn;
                cmd.Transaction = trans;
                cmd.Parameters.AddWithValue("@cid", checkupId);
                cmd.Parameters.AddWithValue("@pid", selectedPatientId);
                cmd.Parameters.AddWithValue("@did", currentDoctorID);
                cmd.Parameters.AddWithValue("@bp", selectedBP);
                cmd.Parameters.AddWithValue("@pulse", selectedPulse);
                cmd.Parameters.AddWithValue("@temp", selectedTemp);
                cmd.Parameters.AddWithValue("@weight", selectedWeight);
                cmd.Parameters.AddWithValue("@complaint", selectedComplaint);
                cmd.Parameters.AddWithValue("@symptoms", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@findings", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@diagnosis", textBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@notes", textBox3.Text.Trim());
                cmd.ExecuteNonQuery();

                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    if (dataGridView2.Rows[i].IsNewRow)
                    {
                        continue;
                    }

                    MySqlCommand rxCmd = new MySqlCommand();
                    rxCmd.CommandText = "INSERT INTO PrescriptionItems (checkup_id, patient_id, medicine_code, medicine_name, dosage, frequency, duration, instructions) " +
                                        "VALUES (@cid, @pid, @code, @medicine, @dosage, @frequency, @duration, @instruction)";
                    rxCmd.Connection = conn;
                    rxCmd.Transaction = trans;
                    rxCmd.Parameters.AddWithValue("@cid", checkupId);
                    rxCmd.Parameters.AddWithValue("@pid", selectedPatientId);

                    string medicineCode = "";
                    if (dataGridView2.Rows[i].Cells[5].Value != null)
                    {
                        medicineCode = dataGridView2.Rows[i].Cells[5].Value.ToString();
                    }

                    if (string.IsNullOrEmpty(medicineCode))
                    {
                        rxCmd.Parameters.AddWithValue("@code", DBNull.Value);
                    }
                    else
                    {
                        rxCmd.Parameters.AddWithValue("@code", medicineCode);
                    }

                    string medName = dataGridView2.Rows[i].Cells[0].Value != null ? dataGridView2.Rows[i].Cells[0].Value.ToString() : "";
                    string dosage = dataGridView2.Rows[i].Cells[1].Value != null ? dataGridView2.Rows[i].Cells[1].Value.ToString() : "";
                    string frequency = dataGridView2.Rows[i].Cells[2].Value != null ? dataGridView2.Rows[i].Cells[2].Value.ToString() : "";
                    string duration = dataGridView2.Rows[i].Cells[3].Value != null ? dataGridView2.Rows[i].Cells[3].Value.ToString() : "";
                    string instruction = dataGridView2.Rows[i].Cells[4].Value != null ? dataGridView2.Rows[i].Cells[4].Value.ToString() : "";

                    rxCmd.Parameters.AddWithValue("@medicine", medName);
                    rxCmd.Parameters.AddWithValue("@dosage", dosage);
                    rxCmd.Parameters.AddWithValue("@frequency", frequency);
                    rxCmd.Parameters.AddWithValue("@duration", duration);
                    rxCmd.Parameters.AddWithValue("@instruction", instruction);
                    rxCmd.ExecuteNonQuery();
                }

                for (int i = 0; i < dataGridView3.Rows.Count; i++)
                {
                    if (dataGridView3.Rows[i].IsNewRow)
                    {
                        continue;
                    }

                    MySqlCommand labCmd = new MySqlCommand();
                    labCmd.CommandText = "INSERT INTO LabRequestItems (checkup_id, patient_id, test_code, urgency, clinical_indication) " +
                                         "VALUES (@cid, @pid, @code, @urgency, @indication)";
                    labCmd.Connection = conn;
                    labCmd.Transaction = trans;
                    labCmd.Parameters.AddWithValue("@cid", checkupId);
                    labCmd.Parameters.AddWithValue("@pid", selectedPatientId);

                    string testCode = dataGridView3.Rows[i].Cells[3].Value != null ? dataGridView3.Rows[i].Cells[3].Value.ToString() : "";
                    string urgency = dataGridView3.Rows[i].Cells[1].Value != null ? dataGridView3.Rows[i].Cells[1].Value.ToString() : "";
                    string indication = dataGridView3.Rows[i].Cells[2].Value != null ? dataGridView3.Rows[i].Cells[2].Value.ToString() : "";

                    labCmd.Parameters.AddWithValue("@code", testCode);
                    labCmd.Parameters.AddWithValue("@urgency", urgency);
                    labCmd.Parameters.AddWithValue("@indication", indication);
                    labCmd.ExecuteNonQuery();
                }

                MySqlCommand queueCmd = new MySqlCommand();
                queueCmd.CommandText = "UPDATE Appointments SET status = 'Completed' WHERE appointment_id = @aid";
                queueCmd.Connection = conn;
                queueCmd.Transaction = trans;
                queueCmd.Parameters.AddWithValue("@aid", selectedAppointmentId);
                queueCmd.ExecuteNonQuery();

                MySqlCommand logCmd = new MySqlCommand();
                logCmd.CommandText = "INSERT INTO PatientAccessLogs (staff_id, patient_id, action_taken) VALUES (@sid, @pid, @action)";
                logCmd.Connection = conn;
                logCmd.Transaction = trans;
                logCmd.Parameters.AddWithValue("@sid", currentDoctorID);
                logCmd.Parameters.AddWithValue("@pid", selectedPatientId);
                logCmd.Parameters.AddWithValue("@action", "Saved health checkup " + checkupId);
                logCmd.ExecuteNonQuery();

                trans.Commit();

                MessageBox.Show("RECORD SAVE", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                clearFields();
                loaddata();

                // notify ung doctorform para ma refresh ungyng dashboard queue
                if (OnCheckupSaved != null)
                {
                    OnCheckupSaved.Invoke();
                }
            }
            catch (Exception ex)
            {
                if (trans != null)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch (Exception)
                    {
                    }
                }
                MessageBox.Show("Error saving record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPatientId))
            {
                MessageBox.Show("Please select a patient from the consultation queue.", "No Patient Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PrintPreviewDialog objPreview = new PrintPreviewDialog();
                objPreview.Document = printDocument1;
                objPreview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error previewing prescription: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPatientId))
            {
                MessageBox.Show("Please select a patient from the consultation queue.", "No Patient Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PrintDialog objPrintDialog = new PrintDialog();
                objPrintDialog.Document = printDocument1;
                if (objPrintDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing clinical form: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fontSection = new Font("Segoe UI", 11, FontStyle.Bold);
            Font fontBold = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontNormal = new Font("Segoe UI", 10);
            int x = 60;
            int y = 50;
            int contentWidth = e.PageBounds.Width - 120;

            e.Graphics.DrawString("METRO CARE", fontTitle, Brushes.Black, x, y);
            y += 28;
            e.Graphics.DrawString("CLINICAL CONSULTATION, PRESCRIPTION & LAB REQUEST FORM", fontSection, Brushes.Black, x, y);
            y += 30;

            // patient profile and vitals
            e.Graphics.DrawString("Patient: " + label1.Text, fontNormal, Brushes.Black, x, y);
            e.Graphics.DrawString("Date: " + DateTime.Now.ToString("MMMM dd, yyyy"), fontNormal, Brushes.Black, 520, y);
            y += 20;
            e.Graphics.DrawString("Patient ID: " + patientidLabel.Text + "   |   Blood Type: " + btLabel.Text, fontNormal, Brushes.Black, x, y);
            y += 20;
            e.Graphics.DrawString("Age / Sex: " + ageLabel.Text + " / " + genderLabel.Text, fontNormal, Brushes.Black, x, y);
            y += 20;
            e.Graphics.DrawString("Allergies: " + label22.Text, fontNormal, Brushes.Black, x, y);
            y += 20;
            e.Graphics.DrawString("Vitals - BP: " + bpLabel.Text + "   |   Pulse: " + prLabel.Text + "   |   Weight: " + weightLabel.Text, fontNormal, Brushes.Black, x, y);
            y += 30;

            // diagnosis and clinical notes
            e.Graphics.DrawString("CLINICAL DIAGNOSIS", fontSection, Brushes.Black, x, y);
            y += 22;
            e.Graphics.DrawString("Chief Complaint: " + textBox2.Text, fontNormal, Brushes.Black, new RectangleF(x, y, contentWidth, 38));
            y += 36;
            e.Graphics.DrawString("Findings: " + textBox4.Text, fontNormal, Brushes.Black, new RectangleF(x, y, contentWidth, 38));
            y += 36;
            e.Graphics.DrawString("Final Diagnosis: " + textBox5.Text, fontBold, Brushes.Black, new RectangleF(x, y, contentWidth, 38));
            y += 38;

            // medprescription para sa patients
            e.Graphics.DrawString("MEDICATION PRESCRIPTION (Rx)", fontSection, Brushes.Black, x, y);
            y += 24;

            if (dataGridView2.Rows.Count == 0)
            {
                e.Graphics.DrawString("None prescribed.", fontNormal, Brushes.Black, x, y);
                y += 24;
            }
            else
            {
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    string medName = dataGridView2.Rows[i].Cells[0].Value != null ? dataGridView2.Rows[i].Cells[0].Value.ToString() : "";
                    string dosage = dataGridView2.Rows[i].Cells[1].Value != null ? dataGridView2.Rows[i].Cells[1].Value.ToString() : "";
                    string freq = dataGridView2.Rows[i].Cells[2].Value != null ? dataGridView2.Rows[i].Cells[2].Value.ToString() : "";
                    string duration = dataGridView2.Rows[i].Cells[3].Value != null ? dataGridView2.Rows[i].Cells[3].Value.ToString() : "";
                    string instruction = dataGridView2.Rows[i].Cells[4].Value != null ? dataGridView2.Rows[i].Cells[4].Value.ToString() : "";

                    string line = (i + 1) + ". " + medName + " - " + dosage + ", " + freq + " for " + duration;
                    e.Graphics.DrawString(line, fontBold, Brushes.Black, x, y);
                    y += 18;

                    if (instruction != "")
                    {
                        e.Graphics.DrawString("Instruction: " + instruction, fontNormal, Brushes.Black, x + 20, y);
                        y += 18;
                    }
                    y += 4;
                }
            }

            y += 12;

            // para sa lab requests sa checkup ng patient in doctor forms
            e.Graphics.DrawString("LABORATORY REQUESTS", fontSection, Brushes.Black, x, y);
            y += 24;

            if (dataGridView3.Rows.Count == 0)
            {
                e.Graphics.DrawString("None requested.", fontNormal, Brushes.Black, x, y);
                y += 24;
            }
            else
            {
                for (int i = 0; i < dataGridView3.Rows.Count; i++)
                {
                    string testName = "";
                    if (dataGridView3.Rows[i].Cells[0].Value != null)
                    {
                        testName = dataGridView3.Rows[i].Cells[0].Value.ToString();
                    }

                    string urgency = "";
                    if (dataGridView3.Rows[i].Cells[1].Value != null)
                    {
                        urgency = dataGridView3.Rows[i].Cells[1].Value.ToString();
                    }

                    string indication = "";
                    if (dataGridView3.Rows[i].Cells[2].Value != null)
                    {
                        indication = dataGridView3.Rows[i].Cells[2].Value.ToString();
                    }

                    string labLine = (i + 1) + ". " + testName + " (" + urgency + ")";
                    if (indication != "")
                    {
                        labLine = labLine + " - " + indication;
                    }
                    e.Graphics.DrawString(labLine, fontNormal, Brushes.Black, x, y);
                    y += 20;
                }
            }

            y += 12;
            e.Graphics.DrawString("Plan and Advice:", fontBold, Brushes.Black, x, y);
            y += 20;
            e.Graphics.DrawString(textBox3.Text, fontNormal, Brushes.Black, new RectangleF(x, y, contentWidth, 90));

            e.Graphics.DrawString("______________________________", fontNormal, Brushes.Black, 480, e.PageBounds.Height - 100);
            e.Graphics.DrawString("Dr. " + currentDoctorName, fontNormal, Brushes.Black, 520, e.PageBounds.Height - 78);
        }

        void clearFields()
        {
            selectedAppointmentId = 0;
            selectedPatientId = "";
            selectedComplaint = "";
            hasVitals = false;
            selectedBP = "";
            selectedPulse = 0;
            selectedTemp = 0;
            selectedWeight = 0;

            label1.Text = "Patient Name";
            patientidLabel.Text = "Patient ID";
            genderLabel.Text = "";
            ageLabel.Text = "";
            btLabel.Text = "";
            bpLabel.Text = "";
            prLabel.Text = "";
            weightLabel.Text = "";
            label22.Text = "";

            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox3.Clear();

            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            textBox1.Clear();
            comboBox2.SelectedIndex = -1;
            textBox6.Clear();
            textBox7.Clear();
            dataGridView2.Rows.Clear();

            comboBox4.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox8.Clear();
            dataGridView3.Rows.Clear();

            errorProvider1.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void weightLabel_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter_1(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void dgvQueue_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
