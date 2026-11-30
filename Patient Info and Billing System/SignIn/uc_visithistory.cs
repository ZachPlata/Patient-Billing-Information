using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System
{
    public partial class uc_visithistory : Form
    {
        public Control mainPanel;

        public uc_visithistory()
        {
            InitializeComponent();
        }

        public void LoadVisitHistory(string patientId)
        {
            visithistoryDataGridView.Rows.Clear();
            totalbillTxtbox.Clear();
            totalpaidTxtbox.Clear();
            balanceTxtbox.Clear();

            if (string.IsNullOrWhiteSpace(patientId))
            {
                return;
            }

            MySqlConnection conn = new MySqlConnection("server=localhost; database=metro_care_db; uid=root");
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader reader;

            try
            {
                conn.Open();
                cmd.Connection = conn;

                cmd.CommandText =
                    "SELECT DATE_FORMAT(a.scheduled_date, '%Y-%m-%d') AS visit_date, COALESCE(u.full_name, 'Unassigned') AS doctor_name, CONCAT('Appointment - ', a.reason) AS diagnosis, a.status AS follow_up " +
                    "FROM Appointments a LEFT JOIN Users u ON a.doctor_id = u.user_id WHERE a.patient_id = '" + patientId + "' " +
                    "UNION " +
                    "SELECT DATE_FORMAT(ad.admission_date, '%Y-%m-%d') AS visit_date, COALESCE(u.full_name, 'Unassigned') AS doctor_name, CONCAT('Admitted - ', ad.status) AS diagnosis, COALESCE(ad.discharge_notes, '') AS follow_up " +
                    "FROM Admissions ad LEFT JOIN Users u ON ad.admitted_by_nurse_id = u.user_id WHERE ad.patient_id = '" + patientId + "' " +
                    "UNION " +
                    "SELECT DATE_FORMAT(h.checkup_date, '%Y-%m-%d') AS visit_date, COALESCE(u.full_name, 'Unassigned') AS doctor_name, COALESCE(h.final_diagnosis, '') AS diagnosis, COALESCE(h.clinical_notes, '') AS follow_up " +
                    "FROM HealthCheckups h LEFT JOIN Users u ON h.doctor_id = u.user_id WHERE h.patient_id = '" + patientId + "' " +
                    "ORDER BY visit_date DESC";

                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    visithistoryDataGridView.Rows.Add(
                        reader["visit_date"].ToString(),
                        reader["doctor_name"].ToString(),
                        reader["diagnosis"].ToString(),
                        reader["follow_up"].ToString()
                    );
                }
                reader.Close();

                cmd.CommandText = "SELECT COALESCE(SUM(total_amount), 0) AS total_billed, COALESCE(SUM(amount_paid), 0) AS total_paid, COALESCE(SUM(remaining_balance), 0) AS balance FROM BillingRecords WHERE patient_id = '" + patientId + "'";
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    totalbillTxtbox.Text = Convert.ToDecimal(reader["total_billed"]).ToString("N2");
                    totalpaidTxtbox.Text = Convert.ToDecimal(reader["total_paid"]).ToString("N2");
                    balanceTxtbox.Text = Convert.ToDecimal(reader["balance"]).ToString("N2");
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        public void ClearVisitHistory()
        {
            visithistoryDataGridView.Rows.Clear();
            totalbillTxtbox.Clear();
            totalpaidTxtbox.Clear();
            balanceTxtbox.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (mainPanel != null)
            {
                NurseDashBoard.uc_PatientAppointment uc = new NurseDashBoard.uc_PatientAppointment();
                uc.Dock = DockStyle.Fill;
                mainPanel.Controls.Clear();
                mainPanel.Controls.Add(uc);
                uc.Show();
            }
            this.Close();
        }
    }
}
