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
            LoadRoomTypes();
            LoadRoomStatuses();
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

        private void LoadRoomTypes()
        {
            MySqlConnection conn = new MySqlConnection(connString);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader reader;

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "SELECT DISTINCT room_type FROM rooms ORDER BY room_type ASC";
                reader = cmd.ExecuteReader();

                cboRoomType.Items.Clear();
                while (reader.Read())
                {
                    cboRoomType.Items.Add(reader["room_type"].ToString());
                }
                reader.Close();
                conn.Close();

                if (cboRoomType.Items.Count > 0)
                {
                    cboRoomType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void LoadRoomStatuses()
        {
            MySqlConnection conn = new MySqlConnection(connString);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader reader;

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "SHOW COLUMNS FROM rooms LIKE 'status'";
                reader = cmd.ExecuteReader();

                cboStatus.Items.Clear();
                if (reader.Read())
                {
                    string typeDef = reader["Type"].ToString();
                    if (typeDef.StartsWith("enum(") && typeDef.EndsWith(")"))
                    {
                        string inner = typeDef.Substring(5, typeDef.Length - 6);
                        string[] parts = inner.Split(',');
                        for (int i = 0; i < parts.Length; i++)
                        {
                            string val = parts[i].Trim().Trim('\'');
                            cboStatus.Items.Add(val);
                        }
                    }
                }
                reader.Close();
                conn.Close();

                if (cboStatus.Items.Count > 0)
                {
                    cboStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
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

        private void ClearRoomFields()
        {
            errorProvider1.Clear();
            selectedRoomID = 0;
            lblSelectedRoom.Text = "Selected Room: None";
            txtRoomName.Clear();
            if (cboRoomType.Items.Count > 0)
            {
                cboRoomType.SelectedIndex = 0;
            }
            else
            {
                cboRoomType.Text = "";
            }
            if (cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }
            cboDoctor.SelectedIndex = -1;
            txtRoomName.Focus();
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

                txtRoomName.Text = objRow.Cells["room_name"].Value.ToString();
                cboRoomType.Text = objRow.Cells["room_type"].Value.ToString();
                cboStatus.Text = objRow.Cells["status"].Value.ToString();

                if (objRow.Cells["doctor_id"].Value != DBNull.Value && objRow.Cells["doctor_id"].Value != null)
                {
                    cboDoctor.SelectedValue = objRow.Cells["doctor_id"].Value.ToString();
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

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (txtRoomName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtRoomName, "Room Name is required.");
                txtRoomName.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (cboRoomType.Text.Trim() == "")
            {
                errorProvider1.SetError(cboRoomType, "Room Type is required.");
                cboRoomType.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (cboStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboStatus, "Status is required.");
                cboStatus.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            DialogResult answer;
            answer = MessageBox.Show("Do you want to save this room?", "Add Room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connString);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "INSERT INTO rooms (room_name, room_type, status) VALUES (@room_name, @room_type, @status)";
                cmd.Parameters.AddWithValue("@room_name", txtRoomName.Text.Trim());
                cmd.Parameters.AddWithValue("@room_type", cboRoomType.Text.Trim());
                cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Room added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomTypes();
                ClearRoomFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnUpdateRoom_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (selectedRoomID == 0)
            {
                MessageBox.Show("Please select a room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtRoomName.Text.Trim() == "")
            {
                errorProvider1.SetError(txtRoomName, "Room Name is required.");
                txtRoomName.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (cboRoomType.Text.Trim() == "")
            {
                errorProvider1.SetError(cboRoomType, "Room Type is required.");
                cboRoomType.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (cboStatus.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboStatus, "Status is required.");
                cboStatus.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            DialogResult answer;
            answer = MessageBox.Show("Do you want to update this room?", "Update Room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connString);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "UPDATE rooms SET room_name = @room_name, room_type = @room_type, status = @status WHERE room_id = @room_id";
                cmd.Parameters.AddWithValue("@room_name", txtRoomName.Text.Trim());
                cmd.Parameters.AddWithValue("@room_type", cboRoomType.Text.Trim());
                cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                cmd.Parameters.AddWithValue("@room_id", selectedRoomID);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Room updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomTypes();
                ClearRoomFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (selectedRoomID == 0)
            {
                MessageBox.Show("Please select a room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer;
            answer = MessageBox.Show("Do you want to delete this room?", "Delete Room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection(connString);
            MySqlCommand cmd = new MySqlCommand();

            try
            {
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "DELETE FROM rooms WHERE room_id = @room_id";
                cmd.Parameters.AddWithValue("@room_id", selectedRoomID);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Room deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomTypes();
                ClearRoomFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnClearRoom_Click(object sender, EventArgs e)
        {
            ClearRoomFields();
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

                string doctorId = cboDoctor.SelectedValue.ToString() ?? "";

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();

                MySqlCommand checkCmd = new MySqlCommand();
                checkCmd.Connection = conn;
                checkCmd.CommandText = "SELECT COUNT(*) FROM rooms WHERE doctor_id = @doctor_id AND room_id <> @room_id";
                checkCmd.Parameters.AddWithValue("@doctor_id", doctorId);
                checkCmd.Parameters.AddWithValue("@room_id", selectedRoomID);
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
                cmd.CommandText = "UPDATE rooms SET doctor_id = @doctor_id WHERE room_id = @room_id";
                cmd.Parameters.AddWithValue("@doctor_id", doctorId);
                cmd.Parameters.AddWithValue("@room_id", selectedRoomID);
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

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
