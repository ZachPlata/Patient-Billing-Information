using MySql.Data.MySqlClient;
using Patient_Info_and_Billing_System.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Doctor
{
    public partial class uc_PatientRecords : UserControl
    {
        string connstring = "server=localhost; database=metro_care_db; uid=root";

        public uc_PatientRecords()
        {
            InitializeComponent();
            loadDoctors();
            loaddata();
        }

        void loadDoctors()
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            try
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT user_id, full_name FROM Users WHERE role = 'Doctor' AND status = 'ACTIVE' ORDER BY full_name ASC",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboAssignedDoctor.DataSource = dt;
                cboAssignedDoctor.DisplayMember = "full_name";
                cboAssignedDoctor.ValueMember = "user_id";
                cboAssignedDoctor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        void loaddata()
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader rd;

            try
            {
                conn.Open();
                cmd.CommandText = "SELECT patient_id, full_name, date_of_birth, contact_number FROM Patients ORDER BY full_name ASC";
                cmd.Connection = conn;
                rd = cmd.ExecuteReader();

                patrecordDataGridView.Rows.Clear();

                while (rd.Read())
                {
                    DateTime birthDate = Convert.ToDateTime(rd["date_of_birth"]);
                    int age = DateTime.Now.Year - birthDate.Year;
                    if (birthDate > DateTime.Now.AddYears(-age))
                    {
                        age--;
                    }

                    patrecordDataGridView.Rows.Add(
                        rd["patient_id"].ToString(),
                        rd["full_name"].ToString(),
                        age.ToString(),
                        rd["contact_number"].ToString()
                    );
                }

                rd.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error patient records load: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        void clearFields()
        {
            errorProvider1.Clear();
            textBox5.Clear();
            fullnameTxtbox.Clear();
            birthdayTxtbox.Clear();
            ageTxtbox.Clear();
            genderCmbBox.SelectedIndex = -1;
            statusCmbBox.SelectedIndex = -1;
            addressTxtbox.Clear();
            contactnoTxtbox.Clear();
            emrgncycontactpersonTxtbox.Clear();
            emrgncycontactnoTxtbox.Clear();
            bloodtypeCmbbox.SelectedIndex = -1;
            allergiesTxtbox.Clear();
            currentmedTxtbox.Clear();
            medhistoryTxtbox.Clear();
            cboAssignedDoctor.SelectedIndex = -1;
            txtScheduleVisit.Clear();
            txtAdmissionRecord.Clear();
            patrecordDataGridView.Rows.Clear();
        }

        private void patrecordDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            errorProvider1.Clear();

            object cellValue = patrecordDataGridView.Rows[e.RowIndex].Cells[0].Value;
            if (cellValue == null)
            {
                return;
            }

            string patientId = cellValue.ToString();
            if (patientId == "")
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader rd;

            try
            {
                conn.Open();
                cmd.CommandText = "SELECT * FROM Patients WHERE patient_id = '" + patientId + "'";
                cmd.Connection = conn;
                rd = cmd.ExecuteReader();

                string savedHistory = "";
                string savedMeds = "";

                if (rd.Read())
                {
                    textBox5.Text = rd["patient_id"].ToString();
                    fullnameTxtbox.Text = rd["full_name"].ToString();
                    genderCmbBox.Text = rd["gender"].ToString();
                    statusCmbBox.Text = rd["current_status"].ToString();
                    contactnoTxtbox.Text = rd["contact_number"].ToString();
                    addressTxtbox.Text = rd["address"].ToString();
                    emrgncycontactpersonTxtbox.Text = rd["emergency_contact_name"].ToString();
                    emrgncycontactnoTxtbox.Text = rd["emergency_contact_phone"].ToString();
                    bloodtypeCmbbox.Text = rd["blood_type"].ToString();
                    allergiesTxtbox.Text = rd["allergies"].ToString();

                    if (rd["medical_history"] != DBNull.Value)
                    {
                        savedHistory = rd["medical_history"].ToString();
                    }
                    if (rd["current_medications"] != DBNull.Value)
                    {
                        savedMeds = rd["current_medications"].ToString();
                    }
                    if (rd["assigned_doctor_id"] != DBNull.Value)
                    {
                        cboAssignedDoctor.SelectedValue = rd["assigned_doctor_id"].ToString();
                    }
                    else
                    {
                        cboAssignedDoctor.SelectedIndex = -1;
                    }

                    DateTime birthDate = Convert.ToDateTime(rd["date_of_birth"]);
                    birthdayTxtbox.Text = birthDate.ToString("yyyy-MM-dd");

                    int age = DateTime.Now.Year - birthDate.Year;
                    if (birthDate > DateTime.Now.AddYears(-age))
                    {
                        age--;
                    }
                    ageTxtbox.Text = age.ToString();
                }
                rd.Close();

                if (savedHistory != "")
                {
                    medhistoryTxtbox.Text = savedHistory;
                }
                else
                {
                    cmd.CommandText = "SELECT h.checkup_date, u.full_name, h.final_diagnosis, h.clinical_notes " +
                        "FROM HealthCheckups h LEFT JOIN Users u ON h.doctor_id = u.user_id " +
                        "WHERE h.patient_id = '" + patientId + "' ORDER BY h.checkup_date DESC";
                    rd = cmd.ExecuteReader();
                    string historyText = "";

                    while (rd.Read())
                    {
                        string diagnosis = rd["final_diagnosis"].ToString();
                        if (diagnosis != "")
                        {
                            if (historyText == "")
                            {
                                historyText = diagnosis;
                            }
                            else
                            {
                                historyText = historyText + "; " + diagnosis;
                            }
                        }
                    }
                    medhistoryTxtbox.Text = historyText;
                    rd.Close();
                }

                if (savedMeds != "")
                {
                    currentmedTxtbox.Text = savedMeds;
                }
                else
                {
                    cmd.CommandText = "SELECT medicine_name, dosage, frequency FROM PrescriptionItems " +
                        "WHERE patient_id = '" + patientId + "' ORDER BY date_prescribed DESC";
                    rd = cmd.ExecuteReader();
                    string medsText = "";

                    while (rd.Read())
                    {
                        string entry = rd["medicine_name"].ToString() + " (" + rd["dosage"].ToString() + ", " + rd["frequency"].ToString() + ")";

                        if (medsText == "")
                        {
                            medsText = entry;
                        }
                        else
                        {
                            medsText = medsText + "; " + entry;
                        }
                    }
                    currentmedTxtbox.Text = medsText;
                    rd.Close();
                }


                cmd.CommandText = "SELECT DATE_FORMAT(a.scheduled_date, '%Y-%m-%d') AS visit_date, a.scheduled_time, " +
                    "COALESCE(u.full_name, 'Unassigned') AS doctor_name, COALESCE(r.room_name, 'No room') AS room_name, a.status, a.reason " +
                    "FROM Appointments a " +
                    "LEFT JOIN Users u ON a.doctor_id = u.user_id " +
                    "LEFT JOIN rooms r ON a.room_id = r.room_id " +
                    "WHERE a.patient_id = '" + patientId + "' ORDER BY a.scheduled_date DESC, a.scheduled_time DESC";
                rd = cmd.ExecuteReader();
                string scheduleText = "";
                while (rd.Read())
                {
                    string rowText = rd["visit_date"].ToString() + " " + rd["scheduled_time"].ToString() +
                        " | Dr. " + rd["doctor_name"].ToString() +
                        " (" + rd["room_name"].ToString() + ") - " + rd["status"].ToString() +
                        " | Reason: " + rd["reason"].ToString();
                    if (scheduleText == "")
                    {
                        scheduleText = rowText;
                    }
                    else
                    {
                        scheduleText = scheduleText + Environment.NewLine + rowText;
                    }
                }
                if (scheduleText == "")
                {
                    scheduleText = "No scheduled visits found.";
                }
                txtScheduleVisit.Text = scheduleText;
                rd.Close();


                cmd.CommandText = "SELECT DATE_FORMAT(ad.admission_date, '%Y-%m-%d %h:%i %p') AS admit_dt, " +
                    "CASE WHEN ad.discharge_date IS NULL THEN 'Not discharged' ELSE DATE_FORMAT(ad.discharge_date, '%Y-%m-%d %h:%i %p') END AS disch_dt, " +
                    "rb.room_number, rb.bed_number, rb.room_type, ad.status, COALESCE(ad.discharge_notes, '') AS notes " +
                    "FROM Admissions ad " +
                    "LEFT JOIN RoomsBeds rb ON ad.bed_id = rb.bed_id " +
                    "WHERE ad.patient_id = '" + patientId + "' ORDER BY ad.admission_date DESC";
                rd = cmd.ExecuteReader();
                string admissionText = "";
                while (rd.Read())
                {
                    string rowText = "Status: " + rd["status"].ToString() +
                        " | Room/Bed: " + rd["room_number"].ToString() + " - " + rd["bed_number"].ToString() + " (" + rd["room_type"].ToString() + ")" +
                        Environment.NewLine + "Admitted: " + rd["admit_dt"].ToString() + " | Discharged: " + rd["disch_dt"].ToString();
                    if (rd["notes"].ToString() != "")
                    {
                        rowText = rowText + Environment.NewLine + "Notes: " + rd["notes"].ToString();
                    }
                    if (admissionText == "")
                    {
                        admissionText = rowText;
                    }
                    else
                    {
                        admissionText = admissionText + Environment.NewLine + "---" + Environment.NewLine + rowText;
                    }
                }
                if (admissionText == "")
                {
                    admissionText = "No admission or discharge records found.";
                }
                txtAdmissionRecord.Text = admissionText;
                rd.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patient details: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            loaddata();

            if (textBox1.Text.Trim() == "")
            {
                loaddata();
                return;
            }

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader rd;

            try
            {
                conn.Open();
                cmd.CommandText = "SELECT patient_id, full_name, date_of_birth, contact_number FROM Patients " +
                    "WHERE patient_id LIKE '%" + textBox1.Text.Trim() + "%' " +
                    "OR full_name LIKE '%" + textBox1.Text.Trim() + "%' " +
                    "ORDER BY full_name ASC";
                cmd.Connection = conn;
                rd = cmd.ExecuteReader();

                patrecordDataGridView.Rows.Clear();

                if (rd.HasRows)
                {
                    while (rd.Read())
                    {
                        DateTime birthDate = Convert.ToDateTime(rd["date_of_birth"]);
                        int age = DateTime.Now.Year - birthDate.Year;
                        if (birthDate > DateTime.Now.AddYears(-age))
                        {
                            age--;
                        }

                        patrecordDataGridView.Rows.Add(
                            rd["patient_id"].ToString(),
                            rd["full_name"].ToString(),
                            age.ToString(),
                            rd["contact_number"].ToString()
                        );
                    }
                }
                else
                {
                    MessageBox.Show("No Record Found");
                }

                rd.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching patient: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        private void updateBtn_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hasError = false;

            if (textBox5.Text.Trim() == "")
            {
                errorProvider1.SetError(textBox5, "Please select a patient record first.");
                hasError = true;
            }

            if (fullnameTxtbox.Text.Trim() == "")
            {
                errorProvider1.SetError(fullnameTxtbox, "Full name is required.");
                hasError = true;
            }

            DateTime birthDate;
            if (!DateTime.TryParse(birthdayTxtbox.Text.Trim(), out birthDate))
            {
                errorProvider1.SetError(birthdayTxtbox, "Please enter a valid birthday (yyyy-MM-dd).");
                hasError = true;
            }

            if (genderCmbBox.Text.Trim() == "")
            {
                errorProvider1.SetError(genderCmbBox, "Please select a gender.");
                hasError = true;
            }

            if (contactnoTxtbox.Text.Trim() == "")
            {
                errorProvider1.SetError(contactnoTxtbox, "Contact number is required.");
                hasError = true;
            }

            if (statusCmbBox.Text.Trim() == "")
            {
                errorProvider1.SetError(statusCmbBox, "Please select a status.");
                hasError = true;
            }

            if (hasError)
            {
                return;
            }

            DialogResult answer;
            answer = MessageBox.Show("Do you want to save records?", "Saving Records",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                return;
            }

            string status = "Outpatient";
            if (statusCmbBox.Text != "")
            {
                status = statusCmbBox.Text;
            }

            string allergies = "None known";
            if (allergiesTxtbox.Text.Trim() != "")
            {
                allergies = allergiesTxtbox.Text.Trim();
            }

            string bloodTypeValue = "NULL";
            if (bloodtypeCmbbox.Text != "")
            {
                bloodTypeValue = "'" + bloodtypeCmbbox.Text + "'";
            }

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.CommandText = "UPDATE Patients SET " +
                    "full_name = @full_name, " +
                    "date_of_birth = @date_of_birth, " +
                    "gender = @gender, " +
                    "contact_number = @contact_number, " +
                    "address = @address, " +
                    "emergency_contact_name = @emergency_contact_name, " +
                    "emergency_contact_phone = @emergency_contact_phone, " +
                    "blood_type = @blood_type, " +
                    "allergies = @allergies, " +
                    "medical_history = @medical_history, " +
                    "current_medications = @current_medications, " +
                    "current_status = @current_status, " +
                    "assigned_doctor_id = @assigned_doctor_id " +
                    "WHERE patient_id = @patient_id";
                cmd.Parameters.AddWithValue("@full_name", fullnameTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@date_of_birth", birthDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@gender", genderCmbBox.Text);
                cmd.Parameters.AddWithValue("@contact_number", contactnoTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@address", addressTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@emergency_contact_name", emrgncycontactpersonTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@emergency_contact_phone", emrgncycontactnoTxtbox.Text.Trim());
                if (bloodtypeCmbbox.Text == "")
                {
                    cmd.Parameters.AddWithValue("@blood_type", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@blood_type", bloodtypeCmbbox.Text);
                }
                cmd.Parameters.AddWithValue("@allergies", allergies);
                cmd.Parameters.AddWithValue("@medical_history", medhistoryTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@current_medications", currentmedTxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@current_status", status);
                if (cboAssignedDoctor.SelectedIndex == -1 || cboAssignedDoctor.SelectedValue == null)
                {
                    cmd.Parameters.AddWithValue("@assigned_doctor_id", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@assigned_doctor_id", cboAssignedDoctor.SelectedValue.ToString());
                }
                cmd.Parameters.AddWithValue("@patient_id", textBox5.Text.Trim());
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();

                MessageBox.Show("RECORD SAVE");
                clearFields();
                loaddata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating patient: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void deactivateBtn_Click(object sender, EventArgs e)
        {
            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Please select a patient record first.");
                return;
            }

            DialogResult answer;
            answer = MessageBox.Show("Do you want to deactivate the records?", "Deactivate Records",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.No)
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.CommandText = "UPDATE Patients SET current_status = 'Discharged' WHERE patient_id = '" + textBox5.Text.Trim() + "'";
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();

                MessageBox.Show("RECORD SAVE");
                clearFields();
                loaddata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating patient: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form parentForm = this.FindForm();
            if (parentForm != null && parentForm is DoctorForm)
            {
                DoctorForm doctorForm = (DoctorForm)parentForm;
                doctorForm.OpenHealthCheckup();
            }
            else if (this.Parent != null)
            {
                Control parentPanel = this.Parent;
                uc_DocHealthCheckUp checkupForm = new uc_DocHealthCheckUp();
                checkupForm.Dock = DockStyle.Fill;
                parentPanel.Controls.Clear();
                parentPanel.Controls.Add(checkupForm);
            }
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void fullnameTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void birthdayTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void genderCmbBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void statusCmbBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ageTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void contactnoTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void addressTxtbox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void bloodtypeCmbbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void emrgncycontactnoTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void allergiesTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void medhistoryTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void currentmedTxtbox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void totalbillTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void totalpaidTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void balanceTxtbox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void genderCmbBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void PatientForm_Load(object sender, EventArgs e)
        {

        }

        private void currentmedTxtbox_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void visithistoryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void currentmedTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            uc_visithistory frm = new uc_visithistory();
            frm.mainPanel = this.Parent;
            frm.LoadVisitHistory(textBox5.Text.Trim());
            frm.Show();
        }

        private void cboAssignedDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
