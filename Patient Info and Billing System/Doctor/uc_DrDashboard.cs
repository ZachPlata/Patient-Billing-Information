using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Doctor
{
    public partial class uc_DrDashboard : UserControl
    {
        string connstring = "server=localhost; database=metro_care_db; uid=root";

        // Set by DoctorForm before the control is shown
        public string currentDoctorID = "";
        public string currentDoctorName = "";

        // Callback so the dashboard can ask DoctorForm to open the Health Checkup panel
        public Action<string, int> OnOpenCheckup;

        public uc_DrDashboard()
        {
            InitializeComponent();
        }

        private void DrDashboard_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All");
            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("In Consultation");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Cancelled");
            cmbStatus.Items.Add("No-Show");
            cmbStatus.SelectedIndex = 0;

            Refresh();
        }

        // Public refresh called by DoctorForm after a checkup is saved 
        public new void Refresh()
        {
            loadSummaryCounts();
            loaddata();
        }

        // ── Summary cards ──
        private void loadSummaryCounts()
        {
            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT " +
                        "COUNT(*) AS total_assigned, " +
                        "SUM(CASE WHEN status = 'Completed' THEN 1 ELSE 0 END) AS total_completed " +
                        "FROM Appointments";

                    if (!string.IsNullOrEmpty(currentDoctorID))
                        sql += " WHERE doctor_id = @did";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(currentDoctorID))
                            cmd.Parameters.AddWithValue("@did", currentDoctorID);

                        using (MySqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                lblAssignedCount.Text = rd["total_assigned"].ToString();
                                lblCompletedCount.Text = rd["total_completed"] == DBNull.Value
                                    ? "0"
                                    : rd["total_completed"].ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblAssignedCount.Text = "-";
                    lblCompletedCount.Text = "-";
                    System.Diagnostics.Debug.WriteLine("loadSummaryCounts error: " + ex.Message);
                }
            }
        }

        // ── Appointment grid ──────────────────────────────────────────────────────
        public void loaddata()
        {
            string searchKeyword = txtSearch.Text.Trim();
            string selectedStatus = cmbStatus.SelectedItem?.ToString() ?? "All";

            string sql =
                "SELECT a.appointment_id AS `Appt ID`, " +
                "a.patient_id AS `Patient ID`, " +
                "p.full_name AS `Patient Name`, " +
                "a.reason AS `Reason / Complaint`, " +
                "DATE_FORMAT(a.scheduled_date, '%Y-%m-%d') AS `Date`, " +
                "a.scheduled_time AS `Time`, " +
                "a.status AS `Status` " +
                "FROM Appointments a " +
                "INNER JOIN Patients p ON a.patient_id = p.patient_id " +
                "WHERE 1 = 1 ";

            if (!string.IsNullOrEmpty(currentDoctorID))
                sql += "AND a.doctor_id = @did ";

            if (!string.IsNullOrEmpty(searchKeyword))
                sql += "AND (a.patient_id LIKE @search OR p.full_name LIKE @search) ";

            if (selectedStatus != "All")
                sql += "AND a.status = @status ";

            sql += "ORDER BY a.scheduled_date DESC, a.scheduled_time ASC";

            using (MySqlConnection conn = new MySqlConnection(connstring))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            {
                try
                {
                    if (!string.IsNullOrEmpty(currentDoctorID))
                        cmd.Parameters.AddWithValue("@did", currentDoctorID);

                    if (!string.IsNullOrEmpty(searchKeyword))
                        cmd.Parameters.AddWithValue("@search", "%" + searchKeyword + "%");

                    if (selectedStatus != "All")
                        cmd.Parameters.AddWithValue("@status", selectedStatus);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAppointments.DataSource = dt;

                    // Hide the raw Appt ID column but keep it in the data for navigation
                    if (dgvAppointments.Columns.Contains("Appt ID"))
                        dgvAppointments.Columns["Appt ID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading appointments: " + ex.Message,
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ── Grid row double-click → open Health Checkup for that appointment ─────
        private void dgvAppointments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
                string status = row.Cells["Status"].Value?.ToString() ?? "";

                if (status == "Completed" || status == "Cancelled" || status == "No-Show")
                {
                    MessageBox.Show(
                        $"This appointment is already marked as '{status}' and cannot be opened for consultation.",
                        "Cannot Open", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int appointmentId = Convert.ToInt32(row.Cells["Appt ID"].Value);
                string patientId = row.Cells["Patient ID"].Value?.ToString() ?? "";

                // Invoke the callback so DoctorForm opens the checkup panel
                OnOpenCheckup?.Invoke(patientId, appointmentId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening checkup: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  Toolbar events 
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
            Refresh();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            loaddata();
        }
    }
}
