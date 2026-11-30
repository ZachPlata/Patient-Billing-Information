using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class Access_Logs___Audit_Trail : UserControl
    {
        string connStr = "server=localhost; database=metro_care_db; uid=root; pwd=;";

        bool isPatientLogsView = true;

        public Access_Logs___Audit_Trail()
        {
            InitializeComponent();

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            Column1.DataPropertyName = "timestamp";
            Column2.DataPropertyName = "staff_id";
            Column3.DataPropertyName = "staff_member";
            Column4.DataPropertyName = "patient_id";
            Column5.DataPropertyName = "patient_name";
            Column6.DataPropertyName = "action_taken";

            this.Load += Access_Logs___Audit_Trail_Load;
            button5.Click += button5_Click;
            button6.Click += button6_Click;
            btnFilter.Click += btnFilter_Click;
            txtSearch.TextChanged += btnFilter_Click;
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;
        }

        void NavigateToControl(UserControl nextControl)
        {
            Control container = this.Parent;
            if (container != null)
            {
                container.Controls.Clear();
                nextControl.Dock = DockStyle.Fill;
                container.Controls.Add(nextControl);
                nextControl.Show();
            }
        }

        private void Access_Logs___Audit_Trail_Load(object sender, EventArgs e)
        {
            SetActiveTab(button5);
            LoadPatientAccessLogs();
        }

        void SetActiveTab(Button activeButton)
        {
            button5.BackColor = Color.FromArgb(37, 99, 235);
            button6.BackColor = Color.FromArgb(37, 99, 235);
            activeButton.BackColor = Color.FromArgb(37, 99, 235);
        }

        void LoadPatientAccessLogs()
        {
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                string query = "SELECT pal.timestamp, pal.staff_id, u.full_name AS staff_member, " +
                    "pal.patient_id, p.full_name AS patient_name, pal.action_taken " +
                    "FROM PatientAccessLogs pal " +
                    "INNER JOIN Users u ON pal.staff_id = u.user_id " +
                    "INNER JOIN Patients p ON pal.patient_id = p.patient_id " +
                    "WHERE pal.timestamp BETWEEN @fromDate AND @toDate ";

                if (!string.IsNullOrEmpty(keyword))
                {
                    query += "AND (u.full_name LIKE @search OR p.full_name LIKE @search OR pal.staff_id LIKE @search OR pal.patient_id LIKE @search) ";
                    cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");
                }

                query += "ORDER BY pal.timestamp DESC";
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);

                conn.Open();
                cmd.CommandText = query;
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds, "accessLogs");

                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "accessLogs";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patient access logs: " + ex.Message, "Database Error",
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

        void LoadStaffLoginLogs()
        {
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                string query = "SELECT sll.timestamp, sll.staff_id, u.full_name AS staff_member, " +
                    "'N/A' AS patient_id, 'N/A' AS patient_name, " +
                    "CONCAT(sll.event_type, ' (IP: ', sll.terminal_ip, ')') AS action_taken " +
                    "FROM StaffLoginLogs sll " +
                    "INNER JOIN Users u ON sll.staff_id = u.user_id " +
                    "WHERE sll.timestamp BETWEEN @fromDate AND @toDate ";

                if (!string.IsNullOrEmpty(keyword))
                {
                    query += "AND (u.full_name LIKE @search OR sll.staff_id LIKE @search) ";
                    cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");
                }

                query += "ORDER BY sll.timestamp DESC";
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);

                conn.Open();
                cmd.CommandText = query;
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds, "loginLogs");

                dataGridView1.DataSource = ds;
                dataGridView1.DataMember = "loginLogs";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading staff login/logout logs: " + ex.Message, "Database Error",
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

        private void button5_Click(object sender, EventArgs e)
        {
            isPatientLogsView = true;
            SetActiveTab(button5);
            LoadPatientAccessLogs();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            isPatientLogsView = false;
            SetActiveTab(button6);
            LoadStaffLoginLogs();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (isPatientLogsView)
            {
                LoadPatientAccessLogs();
            }
            if (!isPatientLogsView)
            {
                LoadStaffLoginLogs();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
