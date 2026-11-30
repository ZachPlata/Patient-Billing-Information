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
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            btnClear = new Button();
            btnSave = new Button();
            btnSelectRoom = new Button();
            txtReason = new TextBox();
            lblReason = new Label();
            dtpTime = new DateTimePicker();
            lblTime = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            cboDoctor = new ComboBox();
            lblDoctor = new Label();
            cboRoom = new ComboBox();
            lblRoom = new Label();
            cboPatient = new ComboBox();
            lblPatient = new Label();
            dgvAppointments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(216, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Patient Appointments";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnSelectRoom);
            groupBox1.Controls.Add(txtReason);
            groupBox1.Controls.Add(lblReason);
            groupBox1.Controls.Add(dtpTime);
            groupBox1.Controls.Add(lblTime);
            groupBox1.Controls.Add(dtpDate);
            groupBox1.Controls.Add(lblDate);
            groupBox1.Controls.Add(cboDoctor);
            groupBox1.Controls.Add(lblDoctor);
            groupBox1.Controls.Add(cboRoom);
            groupBox1.Controls.Add(lblRoom);
            groupBox1.Controls.Add(cboPatient);
            groupBox1.Controls.Add(lblPatient);
            groupBox1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(20, 52);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(920, 240);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Appointment";
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPatient.Location = new Point(20, 38);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(56, 17);
            lblPatient.TabIndex = 0;
            lblPatient.Text = "Patient:";
            // 
            // cboPatient
            // 
            cboPatient.DisplayMember = "full_name";
            cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboPatient.FormattingEnabled = true;
            cboPatient.Location = new Point(120, 34);
            cboPatient.Name = "cboPatient";
            cboPatient.Size = new Size(270, 25);
            cboPatient.TabIndex = 1;
            cboPatient.ValueMember = "patient_id";
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoom.Location = new Point(20, 82);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(49, 17);
            lblRoom.TabIndex = 2;
            lblRoom.Text = "Room:";
            // 
            // cboRoom
            // 
            cboRoom.DisplayMember = "room_display";
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(120, 78);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(270, 25);
            cboRoom.TabIndex = 3;
            cboRoom.ValueMember = "room_id";
            cboRoom.SelectedIndexChanged += cboRoom_SelectedIndexChanged;
            // 
            // btnSelectRoom
            // 
            btnSelectRoom.BackColor = Color.FromArgb(14, 116, 144);
            btnSelectRoom.FlatAppearance.BorderSize = 0;
            btnSelectRoom.FlatStyle = FlatStyle.Flat;
            btnSelectRoom.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectRoom.ForeColor = Color.White;
            btnSelectRoom.Location = new Point(120, 110);
            btnSelectRoom.Name = "btnSelectRoom";
            btnSelectRoom.Size = new Size(160, 28);
            btnSelectRoom.TabIndex = 4;
            btnSelectRoom.Text = "Open Room Map...";
            btnSelectRoom.UseVisualStyleBackColor = false;
            btnSelectRoom.Click += btnSelectRoom_Click;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctor.Location = new Point(20, 156);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(55, 17);
            lblDoctor.TabIndex = 5;
            lblDoctor.Text = "Doctor:";
            // 
            // cboDoctor
            // 
            cboDoctor.DisplayMember = "full_name";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(120, 152);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(270, 25);
            cboDoctor.TabIndex = 6;
            cboDoctor.ValueMember = "user_id";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(440, 38);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 17);
            lblDate.TabIndex = 7;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(510, 34);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(150, 25);
            dtpDate.TabIndex = 8;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(680, 38);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(43, 17);
            lblTime.TabIndex = 9;
            lblTime.Text = "Time:";
            // 
            // dtpTime
            // 
            dtpTime.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.Location = new Point(734, 34);
            dtpTime.Name = "dtpTime";
            dtpTime.ShowUpDown = true;
            dtpTime.Size = new Size(150, 25);
            dtpTime.TabIndex = 10;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReason.Location = new Point(440, 82);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(57, 17);
            lblReason.TabIndex = 11;
            lblReason.Text = "Reason:";
            // 
            // txtReason
            // 
            txtReason.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReason.Location = new Point(510, 78);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(374, 98);
            txtReason.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(624, 192);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 32);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Appointment";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(774, 192);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 32);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(20, 308);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(920, 260);
            dgvAppointments.TabIndex = 2;
            // 
            // uc_PatientAppointment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(dgvAppointments);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "uc_PatientAppointment";
            Size = new Size(960, 590);
            Load += uc_PatientAppointment_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label lblTitle;
        private GroupBox groupBox1;
        private Label lblPatient;
        private ComboBox cboPatient;
        private Label lblRoom;
        private ComboBox cboRoom;
        private Button btnSelectRoom;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblTime;
        private DateTimePicker dtpTime;
        private Label lblReason;
        private TextBox txtReason;
        private Button btnSave;
        private Button btnClear;
        private DataGridView dgvAppointments;
    }
}
