using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class Access_Logs___Audit_Trail : UserControl
    {
        string connStr = "server=localhost; database=metro_care_db; uid=root; pwd=;";
        bool isPatientLogs = true;

        public Access_Logs___Audit_Trail()
        {
            InitializeComponent();
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;
            LoadPatientLogs();

            button6.Click += button6_Click;

            txtSearch.TextChanged += btnFilter_Click_1;
        }

        private void Access_Logs___Audit_Trail_Load(object sender, EventArgs e)
        {
            LoadPatientLogs();
        }

        void LoadPatientLogs()
        {
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                string from = dtpFrom.Value.ToString("yyyy-MM-dd 00:00:00");
                string to = dtpTo.Value.ToString("yyyy-MM-dd 23:59:59");

                conn.Open();

                cmd.CommandText = "SELECT l.timestamp AS 'Timestamp', l.staff_id AS 'Staff ID', u.full_name AS 'Staff Member', " +
                    "l.patient_id AS 'Patient ID', p.full_name AS 'Patient Name', l.action_taken AS 'Action Taken' " +
                    "FROM PatientAccessLogs l " +
                    "LEFT JOIN Users u ON l.staff_id = u.user_id " +
                    "LEFT JOIN Patients p ON l.patient_id = p.patient_id " +
                    "WHERE l.timestamp BETWEEN '" + from + "' AND '" + to + "' " +
                    "AND (l.staff_id LIKE '%" + keyword + "%' OR l.patient_id LIKE '%" + keyword + "%' OR u.full_name LIKE '%" + keyword + "%' OR p.full_name LIKE '%" + keyword + "%') " +
                    "ORDER BY l.timestamp DESC";
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds, "abc");
                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "abc";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        void LoadStaffLogs()
        {
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                string from = dtpFrom.Value.ToString("yyyy-MM-dd 00:00:00");
                string to = dtpTo.Value.ToString("yyyy-MM-dd 23:59:59");

                conn.Open();

                cmd.CommandText = "SELECT l.timestamp AS 'Timestamp', l.staff_id AS 'Staff ID', u.full_name AS 'Staff Member', " +
                    "l.event_type AS 'Event Type', l.terminal_ip AS 'Terminal IP' " +
                    "FROM StaffLoginLogs l " +
                    "LEFT JOIN Users u ON l.staff_id = u.user_id " +
                    "WHERE l.timestamp BETWEEN '" + from + "' AND '" + to + "' " +
                    "AND (l.staff_id LIKE '%" + keyword + "%' OR u.full_name LIKE '%" + keyword + "%') " +
                    "ORDER BY l.timestamp DESC";
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds, "abc");
                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "abc";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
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
            isPatientLogs = false;
            LoadStaffLogs();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            isPatientLogs = true;
            LoadPatientLogs();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click_1(object sender, EventArgs e)
        {
            if (isPatientLogs)
            {
                LoadPatientLogs();
            }

            if (!isPatientLogs)
            {
                LoadStaffLogs();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadPatientLogs();
        }
    }
}
