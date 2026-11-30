using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class uc_RoomDoctors : UserControl
    {
        private string connString = "server=localhost;user id=root;database=metro_care_db;password=;";
        private int selectedRoomID = 0;

        public uc_RoomDoctors()
        {
            InitializeComponent();
        }

        private void uc_RoomDoctors_Load(object sender, EventArgs e)
        {
            LoadDoctors();
            LoadRooms();
        }

        private void LoadDoctors()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT user_id, full_name FROM Users WHERE role = 'Doctor' AND status = 'ACTIVE' ORDER BY full_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboDoctor.DataSource = dt;
                cboDoctor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadRooms()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT r.room_id, r.room_name, r.room_type, r.status, r.doctor_id, " +
                    "COALESCE(d.full_name, 'No doctor assigned') AS doctor_name " +
                    "FROM rooms r LEFT JOIN Users d ON r.doctor_id = d.user_id " +
                    "ORDER BY r.room_name",
                    conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRooms.DataSource = dt;

                if (dgvRooms.Columns.Contains("room_id"))
                {
                    dgvRooms.Columns["room_id"].Visible = false;
                }
                if (dgvRooms.Columns.Contains("doctor_id"))
                {
                    dgvRooms.Columns["doctor_id"].Visible = false;
                }
                if (dgvRooms.Columns.Contains("room_name"))
                {
                    dgvRooms.Columns["room_name"].HeaderText = "Room Name";
                }
                if (dgvRooms.Columns.Contains("room_type"))
                {
                    dgvRooms.Columns["room_type"].HeaderText = "Type";
                }
                if (dgvRooms.Columns.Contains("status"))
                {
                    dgvRooms.Columns["status"].HeaderText = "Status";
                }
                if (dgvRooms.Columns.Contains("doctor_name"))
                {
                    dgvRooms.Columns["doctor_name"].HeaderText = "Assigned Doctor";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                DataGridViewRow objRow = dgvRooms.Rows[e.RowIndex];
                selectedRoomID = Convert.ToInt32(objRow.Cells["room_id"].Value);
                lblSelectedRoom.Text = "Selected Room: " + objRow.Cells["room_name"].Value.ToString();

                if (objRow.Cells["doctor_id"].Value != DBNull.Value)
                {
                    cboDoctor.SelectedValue = Convert.ToInt32(objRow.Cells["doctor_id"].Value);
                }
                else
                {
                    cboDoctor.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAssignDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();

                if (selectedRoomID == 0)
                {
                    MessageBox.Show("Please select a room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboDoctor.SelectedIndex == -1 || cboDoctor.SelectedValue == null)
                {
                    errorProvider1.SetError(cboDoctor, "Please select a doctor.");
                    return;
                }

                int doctorId = Convert.ToInt32(cboDoctor.SelectedValue);

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();

                MySqlCommand checkCmd = new MySqlCommand();
                checkCmd.Connection = conn;
                checkCmd.CommandText = "SELECT COUNT(*) FROM rooms WHERE doctor_id = " + doctorId + " AND room_id <> " + selectedRoomID;
                int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existing > 0)
                {
                    conn.Close();
                    MessageBox.Show("This doctor is already assigned to another room.", "Doctor Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer;
                answer = MessageBox.Show("Assign " + cboDoctor.Text + " to this room?", "Assign Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    conn.Close();
                    return;
                }

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "UPDATE rooms SET doctor_id = " + doctorId + " WHERE room_id = " + selectedRoomID;
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Doctor assigned to room.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemoveDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedRoomID == 0)
                {
                    MessageBox.Show("Please select a room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer;
                answer = MessageBox.Show("Remove the assigned doctor from this room?", "Remove Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    return;
                }

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "UPDATE rooms SET doctor_id = NULL WHERE room_id = " + selectedRoomID;
                cmd.ExecuteNonQuery();
                conn.Close();

                cboDoctor.SelectedIndex = -1;
                MessageBox.Show("Doctor removed from room.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
