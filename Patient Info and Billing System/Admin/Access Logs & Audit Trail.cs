using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class Access_Logs___Audit_Trail : UserControl
    {
        string connStr = "server=localhost; database=patientbillingdb; uid=root; pwd=;";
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
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                string from = dtpFrom.Value.ToString("yyyy-MM-dd 00:00:00");
                string to = dtpTo.Value.ToString("yyyy-MM-dd 23:59:59");

                conn.Open();

                cmd.CommandText = "SELECT timestamp, staff_id, patient_id, action_taken FROM PatientAccessLogs " +
                    "WHERE timestamp BETWEEN '" + from + "' AND '" + to + "' " +
                    "AND (staff_id LIKE '%" + keyword + "%' OR patient_id LIKE '%" + keyword + "%') " +
                    "ORDER BY timestamp DESC";
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        void LoadStaffLogs()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = txtSearch.Text.Trim();
                string from = dtpFrom.Value.ToString("yyyy-MM-dd 00:00:00");
                string to = dtpTo.Value.ToString("yyyy-MM-dd 23:59:59");

                conn.Open();

                cmd.CommandText = "SELECT timestamp, staff_id, event_type, terminal_ip FROM StaffLoginLogs " +
                    "WHERE timestamp BETWEEN '" + from + "' AND '" + to + "' " +
                    "AND staff_id LIKE '%" + keyword + "%' " +
                    "ORDER BY timestamp DESC";
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            isPatientLogs = true;
            LoadPatientLogs();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            isPatientLogs = false;
            LoadStaffLogs();
        }

        private void btnFilter_Click(object sender, EventArgs e)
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
    }
}
