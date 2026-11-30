using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NurseDashBoard
{
    public partial class uc_PatientAppointment : UserControl
    {
        private string connString = "server=localhost;user id=root;database=metro_care_db;password=;";

        public uc_PatientAppointment()
        {
            InitializeComponent();
        }

        private void uc_PatientAppointment_Load(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadRooms();
            LoadAppointments();
        }

        private void LoadPatients()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT patient_id, full_name FROM Patients ORDER BY full_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboPatient.DataSource = dt;
                cboPatient.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                // Use Users table without status filter as fallback for older DB schemas
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT user_id, full_name FROM Users WHERE role = 'Doctor' ORDER BY full_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboDoctor.DataSource = dt;
                cboDoctor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // Non-fatal: just leave the combo empty
                System.Diagnostics.Debug.WriteLine("LoadDoctors error: " + ex.Message);
            }
        }

        private void LoadRooms()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT r.room_id, r.doctor_id, CONCAT(r.room_name, ' - ', COALESCE(d.full_name, 'Unassigned')) AS room_display " +
                    "FROM rooms r LEFT JOIN Users d ON r.doctor_id = d.user_id " +
                    "WHERE r.status = 'Available' " +
                    "ORDER BY r.room_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboRoom.DataSource = dt;
                cboRoom.SelectedIndex = -1;
            }
            catch (Exception)
            {
                // rooms table may not exist yet — disable room picker gracefully
                cboRoom.DataSource = null;
                cboRoom.Enabled = false;
            }
        }

        private void LoadAppointments()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT a.appointment_id, p.full_name AS patient_name, d.full_name AS doctor_name, " +
                    "a.scheduled_date, a.scheduled_time, a.reason, a.status " +
                    "FROM Appointments a " +
                    "INNER JOIN Patients p ON a.patient_id = p.patient_id " +
                    "INNER JOIN Users d ON a.doctor_id = d.user_id " +
                    "ORDER BY a.scheduled_date DESC, a.appointment_id DESC",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvAppointments.DataSource = dt;

                if (dgvAppointments.Columns.Contains("appointment_id"))
                {
                    dgvAppointments.Columns["appointment_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadAppointments error: " + ex.Message);
            }
        }

        private void cboRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRoom.SelectedIndex == -1 || cboRoom.SelectedItem == null)
            {
                cboDoctor.Enabled = true;
                return;
            }

            DataRowView objRow = cboRoom.SelectedItem as DataRowView;
            if (objRow != null && objRow["doctor_id"] != DBNull.Value)
            {
                cboDoctor.SelectedValue = objRow["doctor_id"].ToString();
                cboDoctor.Enabled = false;
            }
        }

        private void btnSelectRoom_Click(object sender, EventArgs e)
        {
            frmRoomMap objMap = new frmRoomMap();
            objMap.dtpDate.Value = dtpDate.Value;
            objMap.dtpTime.Value = dtpTime.Value;

            if (objMap.ShowDialog() == DialogResult.OK)
            {
                dtpDate.Value = objMap.dtpDate.Value;
                dtpTime.Value = objMap.dtpTime.Value;
                cboRoom.SelectedValue = objMap.selectedRoomID;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();

                if (cboPatient.SelectedIndex == -1 || cboPatient.SelectedValue == null)
                {
                    errorProvider1.SetError(cboPatient, "Please select a patient.");
                    return;
                }

                if (cboDoctor.SelectedIndex == -1 || cboDoctor.SelectedValue == null)
                {
                    errorProvider1.SetError(cboDoctor, "Please select a doctor.");
                    return;
                }

                if (string.IsNullOrEmpty(txtReason.Text.Trim()))
                {
                    errorProvider1.SetError(txtReason, "Please enter the reason for appointment.");
                    return;
                }

                string slotDate = dtpDate.Value.ToString("yyyy-MM-dd");
                string slotTime = dtpTime.Value.ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();

                string roomValue = "NULL";
                if (cboRoom.SelectedIndex != -1 && cboRoom.SelectedValue != null)
                {
                    int roomId = Convert.ToInt32(cboRoom.SelectedValue);
                    MySqlCommand conflictCmd = new MySqlCommand();
                    conflictCmd.Connection = conn;
                    conflictCmd.CommandText = "SELECT COUNT(*) FROM Appointments WHERE room_id = @roomId " +
                        "AND scheduled_date = @cDate AND scheduled_time = @cTime " +
                        "AND status IN ('Scheduled', 'In Consultation')";
                    conflictCmd.Parameters.AddWithValue("@roomId", roomId);
                    conflictCmd.Parameters.AddWithValue("@cDate", slotDate);
                    conflictCmd.Parameters.AddWithValue("@cTime", slotTime);

                    int conflicts = Convert.ToInt32(conflictCmd.ExecuteScalar());
                    if (conflicts > 0)
                    {
                        conn.Close();
                        MessageBox.Show("This room is already booked at the selected date and time.", "Room Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    roomValue = roomId.ToString();
                }

                DialogResult answer;
                answer = MessageBox.Show("Do you want to save this appointment?", "Save Appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    conn.Close();
                    return;
                }

                string patientId = cboPatient.SelectedValue.ToString().Replace("'", "''");
                string doctorId = cboDoctor.SelectedValue.ToString();
                string reason = txtReason.Text.Trim().Replace("'", "''");

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "INSERT INTO Appointments (patient_id, doctor_id, room_id, scheduled_date, scheduled_time, reason, status) " +
                    "VALUES (@patientId, @doctorId, " + roomValue + ", @slotDate, @slotTime, @reason, 'Scheduled')";
                cmd.Parameters.AddWithValue("@patientId", patientId);
                cmd.Parameters.AddWithValue("@doctorId", doctorId);
                cmd.Parameters.AddWithValue("@slotDate", slotDate);
                cmd.Parameters.AddWithValue("@slotTime", slotTime);
                cmd.Parameters.AddWithValue("@reason", txtReason.Text.Trim());
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Appointment saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            errorProvider1.Clear();
            cboPatient.SelectedIndex = -1;
            cboRoom.SelectedIndex = -1;
            cboDoctor.SelectedIndex = -1;
            cboDoctor.Enabled = true;
            dtpDate.Value = DateTime.Now;
            dtpTime.Value = DateTime.Now;
            txtReason.Clear();
        }

        private void lblReason_Click(object sender, EventArgs e)
        {

        }

        private void txtReason_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
