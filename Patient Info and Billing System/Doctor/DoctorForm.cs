using NurseDashBoard;
using Patient_Info_and_Billing_System.LogIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace Patient_Info_and_Billing_System.Doctor
{
    public partial class DoctorForm : Form
    {
        public string currentDoctorID = "";
        public string currentDoctorName = "";

        public DoctorForm()
        {
            InitializeComponent();
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            // Load dashboard after currentDoctorID has been set by SignIn
            ShowDashboard();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ShowDashboard()
        {
            uc_DrDashboard dashboard = new uc_DrDashboard();
            dashboard.currentDoctorID = currentDoctorID;
            dashboard.currentDoctorName = currentDoctorName;
            dashboard.Dock = DockStyle.Fill;

            // Wire: double-clicking a row on the dashboard opens Health Checkup
            dashboard.OnOpenCheckup = (patientId, appointmentId) =>
            {
                OpenHealthCheckup(appointmentId);
            };

            panelContent.Controls.Clear();
            panelContent.Controls.Add(dashboard);
            ActiveButton(btnDrDashboard);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uc_PatientRecords patientform = new uc_PatientRecords();
            patientform.lblAssignedDoctor.Visible = false;
            patientform.cboAssignedDoctor.Visible = false;
            patientform.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(patientform);

            ActiveButton((Button)sender);
        }

        public void OpenHealthCheckup(int preSelectAppointmentId = 0)
        {
            uc_DocHealthCheckUp doccheckupform = new uc_DocHealthCheckUp();
            doccheckupform.currentDoctorID = currentDoctorID;
            doccheckupform.currentDoctorName = currentDoctorName;
            doccheckupform.PreSelectAppointmentId = preSelectAppointmentId;
            doccheckupform.Dock = DockStyle.Fill;

            // When a checkup is saved, go back to dashboard so counts refresh
            doccheckupform.OnCheckupSaved = () =>
            {
                ShowDashboard();
            };

            panelContent.Controls.Clear();
            panelContent.Controls.Add(doccheckupform);
            ActiveButton(btnHlthCheckup);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenHealthCheckup();
        }

        private void SideNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            date.Text = DateTime.Now.ToLongDateString();
            timer.Text = DateTime.Now.ToLongTimeString();
        }

        private void timer_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void healthCheck2_Load(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ActiveButton(Button currentButton)
        {
            btnDrDashboard.BackColor = Color.FromArgb(17, 34, 64);
            btnHlthCheckup.BackColor = Color.FromArgb(17, 34, 64);
            btnPatientRecord.BackColor = Color.FromArgb(17, 34, 64);
            currentButton.BackColor = Color.FromArgb(37, 99, 235);

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            SignIn frm = new SignIn();
            frm.Show();
            this.Close();
        }

        private void userLabel_Click(object sender, EventArgs e)
        {

        }

        private void specializ_label_Click(object sender, EventArgs e)
        {

        }
    }
}
