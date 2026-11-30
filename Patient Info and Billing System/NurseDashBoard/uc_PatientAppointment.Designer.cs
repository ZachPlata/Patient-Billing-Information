namespace NurseDashBoard
{
    partial class uc_PatientAppointment
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            groupBox1 = new GroupBox();
            txtReason = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            btnSelectRoom = new Button();
            dtpTime = new DateTimePicker();
            dtpDate = new DateTimePicker();
            cboDoctor = new ComboBox();
            lblDoctor = new Label();
            cboRoom = new ComboBox();
            lblRoom = new Label();
            cboPatient = new ComboBox();
            lblPatient = new Label();
            dgvAppointments = new DataGridView();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblBreadcrumb1 = new Label();
            lblBreadcrumb2 = new Label();
            lblActiveBadge = new Label();
            lblTitleIcon = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtReason);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnSelectRoom);
            groupBox1.Controls.Add(dtpTime);
            groupBox1.Controls.Add(dtpDate);
            groupBox1.Controls.Add(cboDoctor);
            groupBox1.Controls.Add(lblDoctor);
            groupBox1.Controls.Add(cboRoom);
            groupBox1.Controls.Add(lblRoom);
            groupBox1.Controls.Add(cboPatient);
            groupBox1.Controls.Add(lblPatient);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(24, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(757, 565);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Appointment";
            // 
            // txtReason
            // 
            txtReason.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReason.Location = new Point(107, 250);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(633, 144);
            txtReason.TabIndex = 12;
            txtReason.TextChanged += txtReason_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(15, 23, 42);
            label3.Location = new Point(57, 202);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 13;
            label3.Text = "Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(15, 23, 42);
            label2.Location = new Point(416, 202);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 12;
            label2.Text = "Time:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(35, 353);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 12;
            label1.Text = "Reason:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(547, 516);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(193, 33);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(348, 516);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(193, 33);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Appointment";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSelectRoom
            // 
            btnSelectRoom.BackColor = Color.FromArgb(17, 34, 64);
            btnSelectRoom.FlatAppearance.BorderSize = 0;
            btnSelectRoom.FlatStyle = FlatStyle.Flat;
            btnSelectRoom.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnSelectRoom.ForeColor = Color.White;
            btnSelectRoom.Location = new Point(203, 136);
            btnSelectRoom.Name = "btnSelectRoom";
            btnSelectRoom.Size = new Size(174, 28);
            btnSelectRoom.TabIndex = 4;
            btnSelectRoom.Text = "Open Room Map...";
            btnSelectRoom.UseVisualStyleBackColor = false;
            btnSelectRoom.Click += btnSelectRoom_Click;
            // 
            // dtpTime
            // 
            dtpTime.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpTime.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.Location = new Point(470, 193);
            dtpTime.Name = "dtpTime";
            dtpTime.ShowUpDown = true;
            dtpTime.Size = new Size(270, 29);
            dtpTime.TabIndex = 10;
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(109, 193);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(268, 29);
            dtpDate.TabIndex = 8;
            // 
            // cboDoctor
            // 
            cboDoctor.DisplayMember = "full_name";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Microsoft Sans Serif", 11.25F);
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(470, 64);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(270, 26);
            cboDoctor.TabIndex = 6;
            cboDoctor.ValueMember = "user_id";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblDoctor.Location = new Point(402, 70);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(62, 20);
            lblDoctor.TabIndex = 5;
            lblDoctor.Text = "Doctor:";
            // 
            // cboRoom
            // 
            cboRoom.DisplayMember = "room_display";
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Font = new Font("Microsoft Sans Serif", 11.25F);
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(107, 104);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(270, 26);
            cboRoom.TabIndex = 3;
            cboRoom.ValueMember = "room_id";
            cboRoom.SelectedIndexChanged += cboRoom_SelectedIndexChanged;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblRoom.Location = new Point(44, 110);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(55, 20);
            lblRoom.TabIndex = 2;
            lblRoom.Text = "Room:";
            // 
            // cboPatient
            // 
            cboPatient.DisplayMember = "full_name";
            cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatient.Font = new Font("Microsoft Sans Serif", 11.25F);
            cboPatient.FormattingEnabled = true;
            cboPatient.Location = new Point(107, 60);
            cboPatient.Name = "cboPatient";
            cboPatient.Size = new Size(270, 26);
            cboPatient.TabIndex = 1;
            cboPatient.ValueMember = "patient_id";
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblPatient.Location = new Point(38, 66);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(63, 20);
            lblPatient.TabIndex = 0;
            lblPatient.Text = "Patient:";
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(802, 88);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(765, 565);
            dgvAppointments.TabIndex = 2;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(248, 250, 252);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblBreadcrumb1);
            panelHeader.Controls.Add(lblBreadcrumb2);
            panelHeader.Controls.Add(lblActiveBadge);
            panelHeader.Controls.Add(lblTitleIcon);
            panelHeader.Location = new Point(24, 3);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1543, 62);
            panelHeader.TabIndex = 14;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(26, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(207, 25);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Patient Appointments";
            // 
            // lblBreadcrumb1
            // 
            lblBreadcrumb1.AutoSize = true;
            lblBreadcrumb1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBreadcrumb1.ForeColor = Color.FromArgb(100, 116, 139);
            lblBreadcrumb1.Location = new Point(0, 2);
            lblBreadcrumb1.Name = "lblBreadcrumb1";
            lblBreadcrumb1.Size = new Size(109, 15);
            lblBreadcrumb1.TabIndex = 0;
            lblBreadcrumb1.Text = "Nurse Workspace  ›";
            // 
            // lblBreadcrumb2
            // 
            lblBreadcrumb2.AutoSize = true;
            lblBreadcrumb2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreadcrumb2.ForeColor = Color.FromArgb(37, 99, 235);
            lblBreadcrumb2.Location = new Point(170, 2);
            lblBreadcrumb2.Name = "lblBreadcrumb2";
            lblBreadcrumb2.Size = new Size(124, 15);
            lblBreadcrumb2.TabIndex = 1;
            lblBreadcrumb2.Text = "Patient Appointment";
            // 
            // lblActiveBadge
            // 
            lblActiveBadge.BackColor = Color.FromArgb(219, 234, 254);
            lblActiveBadge.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveBadge.ForeColor = Color.FromArgb(37, 99, 235);
            lblActiveBadge.Location = new Point(333, 2);
            lblActiveBadge.Name = "lblActiveBadge";
            lblActiveBadge.Size = new Size(92, 18);
            lblActiveBadge.TabIndex = 2;
            lblActiveBadge.Text = "Active Module";
            lblActiveBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitleIcon
            // 
            lblTitleIcon.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblTitleIcon.Location = new Point(3, 23);
            lblTitleIcon.Name = "lblTitleIcon";
            lblTitleIcon.Size = new Size(26, 32);
            lblTitleIcon.TabIndex = 3;
            lblTitleIcon.Text = "≋";
            // 
            // uc_PatientAppointment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelHeader);
            Controls.Add(dgvAppointments);
            Controls.Add(groupBox1);
            Name = "uc_PatientAppointment";
            Size = new Size(1586, 860);
            Load += uc_PatientAppointment_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ErrorProvider errorProvider1;
        private GroupBox groupBox1;
        private Label lblPatient;
        private ComboBox cboPatient;
        private Label lblRoom;
        private ComboBox cboRoom;
        private Button btnSelectRoom;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private TextBox txtReason;
        private Button btnSave;
        private Button btnClear;
        private DataGridView dgvAppointments;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblBreadcrumb1;
        private Label lblBreadcrumb2;
        private Label lblActiveBadge;
        private Label lblTitleIcon;
    }
}
