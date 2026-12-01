using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Admin
{
    public partial class admin_dashboard : UserControl
    {
        string connStr = "server=localhost; database=metro_care_db; uid=root; pwd=;";
        string activeBillId = "";
        string activePatientId = "";
        decimal activeBalance = 0;
        private Form popup;
        private TextBox txtPay;

        public admin_dashboard()
        {
            InitializeComponent();
            comboBox1.Items.Add("All");
            comboBox1.Items.Add("Unpaid");
            comboBox1.Items.Add("Partial");
            comboBox1.Items.Add("Paid");
            comboBox1.Items.Add("Cancelled");
            comboBox1.SelectedIndex = 0;

            dataGridView1.AutoGenerateColumns = false;
            Column1.DataPropertyName = "bill_id";
            Column2.DataPropertyName = "patient_id";
            Column3.DataPropertyName = "full_name";
            Column4.DataPropertyName = "admission_date";
            Column5.DataPropertyName = "discharge_date";
            Column6.DataPropertyName = "billing_status";
            Column7.DataPropertyName = "total_amount";
            Column8.DataPropertyName = "due_date";
            Column9.DataPropertyName = "remaining_balance";

            loaddata();
            textBox1.TextChanged += textBox1_TextChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        public void loaddata()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                MySqlCommand cmd = new MySqlCommand();
                DataSet ds = new DataSet();
                MySqlDataAdapter da = new MySqlDataAdapter();

                string keyword = textBox1.Text.Trim();
                string status = comboBox1.Text;
                string query = "SELECT b.bill_id, b.patient_id, p.full_name, a.admission_date, a.discharge_date, " +
                    "b.billing_status, b.total_amount, b.due_date, b.remaining_balance " +
                    "FROM BillingRecords b " +
                    "LEFT JOIN Patients p ON b.patient_id = p.patient_id " +
                    "LEFT JOIN Admissions a ON b.admission_id = a.admission_id " +
                    "WHERE (b.bill_id LIKE '%" + keyword + "%' OR b.patient_id LIKE '%" + keyword + "%' OR p.full_name LIKE '%" + keyword + "%') ";

                if (status != "All" && status != "")
                {
                    query += "AND b.billing_status = '" + status + "' ";
                }

                query += "ORDER BY b.created_at DESC";

                conn.Open();

                cmd.CommandText = query;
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void button5_Click_2(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a bill first.");

                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            activeBillId = row.Cells["Column1"].Value.ToString();
            activePatientId = row.Cells["Column2"].Value.ToString();
            string status = row.Cells["Column6"].Value.ToString();
            decimal.TryParse(row.Cells["Column9"].Value.ToString(), out activeBalance);

            if (status == "Paid" || activeBalance <= 0)
            {
                MessageBox.Show("This bill is already paid.");

                return;
            }

            if (status == "Cancelled")
            {
                MessageBox.Show("Cancelled bills cannot be paid.");

                return;
            }

            OpenPaymentPopup();
        }

        void OpenPaymentPopup()
        {
            popup = new Form();
            popup.Text = "Pay Bill - " + activeBillId;
            popup.Size = new Size(340, 200);
            popup.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label();
            lbl.Text = "Remaining Balance: " + activeBalance.ToString("0.00");
            lbl.Location = new Point(20, 20);
            lbl.AutoSize = true;

            txtPay = new TextBox();
            txtPay.Text = activeBalance.ToString("0.00");
            txtPay.Location = new Point(20, 50);
            txtPay.Width = 280;

            Button btnPay = new Button();
            btnPay.Text = "Confirm Payment";
            btnPay.Location = new Point(20, 90);
            btnPay.Width = 140;
            btnPay.Click += btnPay_Click;

            popup.Controls.Add(lbl);
            popup.Controls.Add(txtPay);
            popup.Controls.Add(btnPay);
            popup.ShowDialog();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            decimal amount = 0;

            if (!decimal.TryParse(txtPay.Text, out amount))
            {
                MessageBox.Show("Please enter a valid number.");

                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than zero.");

                return;
            }

            if (amount > activeBalance)
            {
                MessageBox.Show("Amount cannot be greater than remaining balance.");

                return;
            }

            SavePayment(amount);

            popup.Close();
            loaddata();
        }

        void SavePayment(decimal amount)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                MySqlCommand cmd = new MySqlCommand();
                string newStatus = "Partial";

                if (activeBalance - amount <= 0)
                {
                    newStatus = "Paid";
                }

                conn.Open();

                cmd.CommandText = "UPDATE BillingRecords SET amount_paid = amount_paid + " + amount + ", " + "billing_status = '" + newStatus + "' WHERE bill_id = '" + activeBillId + "'";
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Payment saved!");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void admin_dashboard_Load_1(object sender, EventArgs e)
        {

        }
    }
}
