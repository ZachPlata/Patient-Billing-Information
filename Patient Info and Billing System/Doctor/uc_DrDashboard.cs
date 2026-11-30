using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Doctor
{
    public partial class DrDashboard : UserControl
    {
        string connstring = "server=localhost; database=metro_care_db; uid=root";
        public string currentDoctorID = "";

        public DrDashboard()
        {
            InitializeComponent();
        }

        private void DrDashboard_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All");
            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;

            loadSummaryCounts();
            loaddata();
        }

        private void loadSummaryCounts()
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader rd;

            try
            {
                conn.Open();
                cmd.Connection = conn;

                string doctorFilter = "";
                if (currentDoctorID != "")
                {
                    doctorFilter = " WHERE doctor_id = @did";
                    cmd.Parameters.AddWithValue("@did", currentDoctorID);
                }

                cmd.CommandText = "SELECT " +
                    "COUNT(*) AS total_assigned, " +
                    "SUM(CASE WHEN status = 'Completed' THEN 1 ELSE 0 END) AS total_completed " +
                    "FROM Appointments" + doctorFilter;

                rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    lblAssignedCount.Text = rd["total_assigned"].ToString();

                    if (rd["total_completed"] == DBNull.Value)
                    {
                        lblCompletedCount.Text = "0";
                    }
                    else
                    {
                        lblCompletedCount.Text = rd["total_completed"].ToString();
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctor summary: " + ex.Message, "Database Error",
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

        public void loaddata()
        {
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            DataSet ds = new DataSet();
            MySqlDataAdapter da = new MySqlDataAdapter();

            try
            {
                conn.Open();

                string searchKeyword = txtSearch.Text.Trim();
                string selectedStatus = "All";
                if (cmbStatus.SelectedItem != null)
                {
                    selectedStatus = cmbStatus.SelectedItem.ToString();
                }

                string query = "SELECT a.appointment_id AS `Appointment ID`, " +
                    "a.patient_id AS `Patient ID`, " +
                    "p.full_name AS `Patient Name`, " +
                    "a.reason AS `Reason / Complaint`, " +
                    "a.scheduled_date AS `Date`, " +
                    "a.scheduled_time AS `Time`, " +
                    "a.status AS `Status` " +
                    "FROM Appointments a " +
                    "INNER JOIN Patients p ON a.patient_id = p.patient_id " +
                    "WHERE 1 = 1 ";

                if (currentDoctorID != "")
                {
                    query += "AND a.doctor_id = @did ";
                    cmd.Parameters.AddWithValue("@did", currentDoctorID);
                }

                if (searchKeyword != "")
                {
                    query += "AND (a.patient_id LIKE @search OR p.full_name LIKE @search) ";
                    cmd.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");
                }

                if (selectedStatus != "All")
                {
                    query += "AND a.status = @status ";
                    cmd.Parameters.AddWithValue("@status", selectedStatus);
                }

                query += "ORDER BY a.scheduled_date DESC, a.scheduled_time ASC";

                cmd.CommandText = query;
                cmd.Connection = conn;

                da.SelectCommand = cmd;
                da.Fill(ds, "appointments");

                dgvAppointments.DataSource = ds;
                dgvAppointments.DataMember = "appointments";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assigned patients: " + ex.Message, "Database Error",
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            loadSummaryCounts();
            loaddata();
        }
    }
}
