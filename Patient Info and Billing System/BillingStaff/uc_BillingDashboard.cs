using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.BillingStaff
{
    public partial class uc_BillingDashboard : UserControl
    {
        public uc_BillingDashboard()
        {
            InitializeComponent();
        }

        void loadcounts()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost; database=metro_care_db; uid=root");
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader reader;

            try
            {
                conn.Open();
                cmd.Connection = conn;

                cmd.CommandText = "SELECT COUNT(*) FROM BillingRecords WHERE billing_status = 'Unpaid'";
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblUnpaidBills.Text = reader[0].ToString();
                }
                reader.Close();

                cmd.CommandText = "SELECT COUNT(*) FROM BillingRecords WHERE billing_status = 'Partial'";
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblPartialBills.Text = reader[0].ToString();
                }
                reader.Close();

                cmd.CommandText = "SELECT IFNULL(SUM(amount_paid), 0) FROM PaymentRecords WHERE DATE(payment_date) = CURDATE()";
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    decimal paidToday = Convert.ToDecimal(reader[0]);
                    lblPaidToday.Text = "₱ " + paidToday.ToString("N2");
                }
                reader.Close();

                cmd.CommandText = "SELECT IFNULL(SUM(remaining_balance), 0) FROM BillingRecords WHERE billing_status IN ('Unpaid', 'Partial')";
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    decimal totalBalance = Convert.ToDecimal(reader[0]);
                    lblTotalBalance.Text = "₱ " + totalBalance.ToString("N2");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading billing counts: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        void loaddata()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost; database=metro_care_db; uid=root");
            MySqlCommand cmd = new MySqlCommand();
            DataSet ds = new DataSet();
            MySqlDataAdapter da = new MySqlDataAdapter();

            try
            {
                conn.Open();
                string search = txtSearch.Text.Trim().Replace("'", "''");
                string status = cmbStatus.Text;

                string query = "SELECT b.bill_id AS `Bill ID`, " +
                               "p.full_name AS `Patient Name`, " +
                               "b.total_amount AS `Total Amount`, " +
                               "b.amount_paid AS `Amount Paid`, " +
                               "b.remaining_balance AS `Balance`, " +
                               "b.billing_status AS `Status`, " +
                               "DATE_FORMAT(b.due_date, '%Y-%m-%d') AS `Due Date` " +
                               "FROM BillingRecords b " +
                               "INNER JOIN Patients p ON b.patient_id = p.patient_id " +
                               "WHERE 1=1 ";

                if (search != "")
                {
                    query += "AND (b.bill_id LIKE '%" + search + "%' OR p.full_name LIKE '%" + search + "%' OR b.patient_id LIKE '%" + search + "%') ";
                }

                if (status != "" && status != "All")
                {
                    query += "AND b.billing_status = '" + status + "' ";
                }

                query += "ORDER BY b.created_at DESC";

                cmd.CommandText = query;
                cmd.Connection = conn;
                da.SelectCommand = cmd;
                da.Fill(ds, "abc");
                dgvBillingOverview.DataSource = ds;
                dgvBillingOverview.DataMember = "abc";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading billing overview: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void uc_BillingDashboard_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            loadcounts();
            loaddata();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            loaddata();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
            loadcounts();
            loaddata();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
