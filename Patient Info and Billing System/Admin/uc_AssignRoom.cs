using MySql.Data.MySqlClient;
using NurseDashBoard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class uc_AssignRoom : UserControl
    {
        private string connString = "server=localhost;user id=root;database=metro_care_db;password=;";
        private int selectedAppointmentID = 0;
        private string selectedDate = "";
        private string selectedTime = "";

        public uc_AssignRoom()
        {
            InitializeComponent();
        }

        private void uc_AssignRoom_Load(object sender, EventArgs e)
        {
            LoadRooms();
            LoadAppointments();
        }

        private void LoadRooms()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT r.room_id, r.doctor_id, CONCAT(r.room_name, ' - ', d.full_name) AS room_display " +
                    "FROM rooms r INNER JOIN Users d ON r.doctor_id = d.user_id " +
                    "WHERE r.status = 'Available' " +
                    "ORDER BY r.room_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboRoom.DataSource = dt;
                cboRoom.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadAppointments()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT a.appointment_id, p.full_name AS patient_name, d.full_name AS doctor_name, " +
                    "a.room_id, COALESCE(r.room_name, 'Not assigned') AS room_name, " +
                    "DATE_FORMAT(a.scheduled_date, '%Y-%m-%d') AS scheduled_date, a.scheduled_time, a.status " +
                    "FROM Appointments a " +
                    "INNER JOIN Patients p ON a.patient_id = p.patient_id " +
                    "INNER JOIN Users d ON a.doctor_id = d.user_id " +
                    "LEFT JOIN rooms r ON a.room_id = r.room_id " +
                    "WHERE a.status IN ('Scheduled', 'In Consultation') " +
                    "ORDER BY a.scheduled_date ASC, a.scheduled_time ASC",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvAppointments.DataSource = dt;

                if (dgvAppointments.Columns.Contains("appointment_id"))
                {
                    dgvAppointments.Columns["appointment_id"].Visible = false;
                }
                if (dgvAppointments.Columns.Contains("room_id"))
                {
                    dgvAppointments.Columns["room_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                DataGridViewRow objRow = dgvAppointments.Rows[e.RowIndex];
                selectedAppointmentID = Convert.ToInt32(objRow.Cells["appointment_id"].Value);
                selectedDate = objRow.Cells["scheduled_date"].Value.ToString();
                selectedTime = objRow.Cells["scheduled_time"].Value.ToString();

                lblSelected.Text = "Selected: " + objRow.Cells["patient_name"].Value.ToString() +
                    " (" + selectedDate + " " + selectedTime + ")";

                if (objRow.Cells["room_id"].Value != DBNull.Value)
                {
                    cboRoom.SelectedValue = Convert.ToInt32(objRow.Cells["room_id"].Value);
                }
                else
                {
                    cboRoom.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSelectRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAppointmentID == 0)
                {
                    MessageBox.Show("Please select an appointment first.", "No Appointment Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                frmRoomMap objMap = new frmRoomMap();
                DateTime parsedDate;
                if (DateTime.TryParse(selectedDate, out parsedDate))
                {
                    objMap.dtpDate.Value = parsedDate;
                }

                DateTime parsedTime;
                if (DateTime.TryParseExact(selectedTime, "hh:mm tt", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsedTime))
                {
                    objMap.dtpTime.Value = parsedTime;
                }

                if (objMap.ShowDialog() == DialogResult.OK)
                {
                    cboRoom.SelectedValue = objMap.selectedRoomID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();

                if (selectedAppointmentID == 0)
                {
                    MessageBox.Show("Please select an appointment first.", "No Appointment Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboRoom.SelectedIndex == -1 || cboRoom.SelectedValue == null)
                {
                    errorProvider1.SetError(cboRoom, "Please select a room.");
                    return;
                }

                int roomId = Convert.ToInt32(cboRoom.SelectedValue);

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();

                MySqlCommand conflictCmd = new MySqlCommand();
                conflictCmd.Connection = conn;
                conflictCmd.CommandText = "SELECT COUNT(*) FROM Appointments WHERE room_id = " + roomId +
                    " AND scheduled_date = '" + selectedDate + "' AND scheduled_time = '" + selectedTime +
                    "' AND status IN ('Scheduled', 'In Consultation') AND appointment_id <> " + selectedAppointmentID;

                int conflicts = Convert.ToInt32(conflictCmd.ExecuteScalar());
                if (conflicts > 0)
                {
                    conn.Close();
                    MessageBox.Show("This room is already booked at the selected date and time.", "Room Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer;
                answer = MessageBox.Show("Assign this room (and its doctor) to the selected appointment?", "Assign Room", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    conn.Close();
                    return;
                }

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "UPDATE Appointments SET room_id = " + roomId + ", " +
                    "doctor_id = (SELECT doctor_id FROM rooms WHERE room_id = " + roomId + ") " +
                    "WHERE appointment_id = " + selectedAppointmentID;
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Room assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedAppointmentID = 0;
                lblSelected.Text = "Selected: None";
                cboRoom.SelectedIndex = -1;
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRooms();
            LoadAppointments();
        }
    }
}
