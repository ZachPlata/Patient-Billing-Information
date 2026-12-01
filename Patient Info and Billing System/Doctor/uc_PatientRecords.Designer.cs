namespace Patient_Info_and_Billing_System.Doctor
{
    partial class uc_PatientRecords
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
            label1 = new Label();
            patrecordDataGridView = new DataGridView();
            PatientIDColumn = new DataGridViewTextBoxColumn();
            PatientNameColumn = new DataGridViewTextBoxColumn();
            AgeColumn = new DataGridViewTextBoxColumn();
            ContactNumberColumn = new DataGridViewTextBoxColumn();
            textBox1 = new TextBox();
            searchBtn = new Button();
            label2 = new Label();
            label3 = new Label();
            fullnameTxtbox = new TextBox();
            label4 = new Label();
            contactnoTxtbox = new TextBox();
            label5 = new Label();
            label6 = new Label();
            emrgncycontactpersonTxtbox = new TextBox();
            label7 = new Label();
            textBox5 = new TextBox();
            label8 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            addressTxtbox = new TextBox();
            currentmedTxtbox = new TextBox();
            emrgncycontactnoTxtbox = new TextBox();
            label17 = new Label();
            label16 = new Label();
            ageTxtbox = new TextBox();
            deactivateBtn = new Button();
            clearBtn = new Button();
            updateBtn = new Button();
            label14 = new Label();
            birthdayTxtbox = new TextBox();
            label10 = new Label();
            statusCmbBox = new ComboBox();
            bloodtypeCmbbox = new ComboBox();
            label15 = new Label();
            medhistoryTxtbox = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label9 = new Label();
            allergiesTxtbox = new TextBox();
            genderCmbBox = new ComboBox();
            lblAssignedDoctor = new Label();
            cboAssignedDoctor = new ComboBox();
            lblScheduleVisit = new Label();
            txtScheduleVisit = new TextBox();
            lblAdmissionRecord = new Label();
            txtAdmissionRecord = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)patrecordDataGridView).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(17, 34, 64);
            label1.Location = new Point(668, 10);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 0;
            label1.Text = "Patient Records";
            // 
            // patrecordDataGridView
            // 
            patrecordDataGridView.AllowUserToAddRows = false;
            patrecordDataGridView.AllowUserToDeleteRows = false;
            patrecordDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            patrecordDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patrecordDataGridView.Columns.AddRange(new DataGridViewColumn[] { PatientIDColumn, PatientNameColumn, AgeColumn, ContactNumberColumn });
            patrecordDataGridView.Cursor = Cursors.IBeam;
            patrecordDataGridView.Location = new Point(668, 80);
            patrecordDataGridView.Margin = new Padding(3, 2, 3, 2);
            patrecordDataGridView.Name = "patrecordDataGridView";
            patrecordDataGridView.ReadOnly = true;
            patrecordDataGridView.RowHeadersWidth = 51;
            patrecordDataGridView.Size = new Size(891, 470);
            patrecordDataGridView.TabIndex = 1;
            patrecordDataGridView.CellClick += patrecordDataGridView_CellClick;
            // 
            // PatientIDColumn
            // 
            PatientIDColumn.HeaderText = "Patient ID";
            PatientIDColumn.MinimumWidth = 6;
            PatientIDColumn.Name = "PatientIDColumn";
            PatientIDColumn.ReadOnly = true;
            // 
            // PatientNameColumn
            // 
            PatientNameColumn.HeaderText = "Name";
            PatientNameColumn.MinimumWidth = 6;
            PatientNameColumn.Name = "PatientNameColumn";
            PatientNameColumn.ReadOnly = true;
            // 
            // AgeColumn
            // 
            AgeColumn.HeaderText = "Age";
            AgeColumn.MinimumWidth = 6;
            AgeColumn.Name = "AgeColumn";
            AgeColumn.ReadOnly = true;
            // 
            // ContactNumberColumn
            // 
            ContactNumberColumn.HeaderText = "Contact No.";
            ContactNumberColumn.MinimumWidth = 6;
            ContactNumberColumn.Name = "ContactNumberColumn";
            ContactNumberColumn.ReadOnly = true;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(668, 40);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search Patient Name / ID";
            textBox1.Size = new Size(626, 32);
            textBox1.TabIndex = 2;
            // 
            // searchBtn
            // 
            searchBtn.BackColor = Color.FromArgb(37, 99, 235);
            searchBtn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            searchBtn.ForeColor = Color.White;
            searchBtn.Location = new Point(916, 40);
            searchBtn.Margin = new Padding(3, 2, 3, 2);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(490, 32);
            searchBtn.TabIndex = 3;
            searchBtn.Text = "Search";
            searchBtn.UseVisualStyleBackColor = false;
            searchBtn.Click += searchBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(17, 34, 64);
            label2.Location = new Point(8, 4);
            label2.Name = "label2";
            label2.Size = new Size(311, 25);
            label2.TabIndex = 0;
            label2.Text = "Patient Profile and Demographics";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(17, 34, 64);
            label3.Location = new Point(12, 34);
            label3.Name = "label3";
            label3.Size = new Size(86, 21);
            label3.TabIndex = 1;
            label3.Text = "Full Name:";
            // 
            // fullnameTxtbox
            // 
            fullnameTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fullnameTxtbox.Location = new Point(12, 56);
            fullnameTxtbox.Margin = new Padding(3, 2, 3, 2);
            fullnameTxtbox.Name = "fullnameTxtbox";
            fullnameTxtbox.Size = new Size(210, 29);
            fullnameTxtbox.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(17, 34, 64);
            label4.Location = new Point(15, 168);
            label4.Name = "label4";
            label4.Size = new Size(74, 21);
            label4.TabIndex = 4;
            label4.Text = "Address:";
            // 
            // contactnoTxtbox
            // 
            contactnoTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contactnoTxtbox.Location = new Point(354, 192);
            contactnoTxtbox.Margin = new Padding(3, 2, 3, 2);
            contactnoTxtbox.Multiline = true;
            contactnoTxtbox.Name = "contactnoTxtbox";
            contactnoTxtbox.Size = new Size(293, 29);
            contactnoTxtbox.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(17, 34, 64);
            label5.Location = new Point(236, 34);
            label5.Name = "label5";
            label5.Size = new Size(69, 21);
            label5.TabIndex = 7;
            label5.Text = "Gender:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(17, 34, 64);
            label6.Location = new Point(354, 168);
            label6.Name = "label6";
            label6.Size = new Size(136, 21);
            label6.TabIndex = 8;
            label6.Text = "Contact Number:";
            // 
            // emrgncycontactpersonTxtbox
            // 
            emrgncycontactpersonTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emrgncycontactpersonTxtbox.Location = new Point(12, 302);
            emrgncycontactpersonTxtbox.Margin = new Padding(3, 2, 3, 2);
            emrgncycontactpersonTxtbox.Multiline = true;
            emrgncycontactpersonTxtbox.Name = "emrgncycontactpersonTxtbox";
            emrgncycontactpersonTxtbox.Size = new Size(310, 59);
            emrgncycontactpersonTxtbox.TabIndex = 9;
            emrgncycontactpersonTxtbox.TextChanged += textBox4_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(17, 34, 64);
            label7.Location = new Point(12, 279);
            label7.Name = "label7";
            label7.Size = new Size(303, 21);
            label7.TabIndex = 10;
            label7.Text = "Emergency Contact Person Relationship:";
            label7.Click += label7_Click;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox5.Location = new Point(442, 56);
            textBox5.Margin = new Padding(3, 2, 3, 2);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(205, 29);
            textBox5.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(17, 34, 64);
            label8.Location = new Point(442, 34);
            label8.Name = "label8";
            label8.Size = new Size(85, 21);
            label8.TabIndex = 12;
            label8.Text = "Patient ID:";
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(addressTxtbox);
            panel1.Controls.Add(currentmedTxtbox);
            panel1.Controls.Add(emrgncycontactnoTxtbox);
            panel1.Controls.Add(label17);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(ageTxtbox);
            panel1.Controls.Add(deactivateBtn);
            panel1.Controls.Add(clearBtn);
            panel1.Controls.Add(updateBtn);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(birthdayTxtbox);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(statusCmbBox);
            panel1.Controls.Add(bloodtypeCmbbox);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(medhistoryTxtbox);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(allergiesTxtbox);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(textBox5);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(emrgncycontactpersonTxtbox);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(genderCmbBox);
            panel1.Controls.Add(contactnoTxtbox);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(fullnameTxtbox);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 6);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 842);
            panel1.TabIndex = 4;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(354, 784);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(106, 42);
            button1.TabIndex = 41;
            button1.Text = "Visit History";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // addressTxtbox
            // 
            addressTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addressTxtbox.Location = new Point(14, 192);
            addressTxtbox.Multiline = true;
            addressTxtbox.Name = "addressTxtbox";
            addressTxtbox.Size = new Size(308, 72);
            addressTxtbox.TabIndex = 40;
            // 
            // currentmedTxtbox
            // 
            currentmedTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            currentmedTxtbox.Location = new Point(327, 516);
            currentmedTxtbox.Multiline = true;
            currentmedTxtbox.Name = "currentmedTxtbox";
            currentmedTxtbox.Size = new Size(320, 226);
            currentmedTxtbox.TabIndex = 39;
            currentmedTxtbox.TextChanged += currentmedTxtbox_TextChanged;
            // 
            // emrgncycontactnoTxtbox
            // 
            emrgncycontactnoTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emrgncycontactnoTxtbox.Location = new Point(12, 395);
            emrgncycontactnoTxtbox.Margin = new Padding(3, 2, 3, 2);
            emrgncycontactnoTxtbox.Name = "emrgncycontactnoTxtbox";
            emrgncycontactnoTxtbox.Size = new Size(310, 29);
            emrgncycontactnoTxtbox.TabIndex = 38;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(12, 372);
            label17.Name = "label17";
            label17.Size = new Size(221, 21);
            label17.TabIndex = 37;
            label17.Text = "Emergency Contact Number:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(236, 92);
            label16.Name = "label16";
            label16.Size = new Size(44, 21);
            label16.TabIndex = 36;
            label16.Text = "Age:";
            // 
            // ageTxtbox
            // 
            ageTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ageTxtbox.Location = new Point(236, 115);
            ageTxtbox.Margin = new Padding(3, 2, 3, 2);
            ageTxtbox.Name = "ageTxtbox";
            ageTxtbox.ReadOnly = true;
            ageTxtbox.Size = new Size(86, 29);
            ageTxtbox.TabIndex = 35;
            // 
            // deactivateBtn
            // 
            deactivateBtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deactivateBtn.Location = new Point(236, 784);
            deactivateBtn.Margin = new Padding(3, 2, 3, 2);
            deactivateBtn.Name = "deactivateBtn";
            deactivateBtn.Size = new Size(106, 42);
            deactivateBtn.TabIndex = 34;
            deactivateBtn.Text = "Deactivate";
            deactivateBtn.UseVisualStyleBackColor = true;
            deactivateBtn.Click += deactivateBtn_Click;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clearBtn.Location = new Point(114, 784);
            clearBtn.Margin = new Padding(3, 2, 3, 2);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(108, 42);
            clearBtn.TabIndex = 33;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += button3_Click;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = Color.FromArgb(37, 99, 235);
            updateBtn.FlatStyle = FlatStyle.Flat;
            updateBtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            updateBtn.ForeColor = Color.White;
            updateBtn.Location = new Point(15, 784);
            updateBtn.Margin = new Padding(3, 2, 3, 2);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(93, 42);
            updateBtn.TabIndex = 32;
            updateBtn.Text = "Update";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(14, 92);
            label14.Name = "label14";
            label14.Size = new Size(75, 21);
            label14.TabIndex = 30;
            label14.Text = "Birthday:";
            // 
            // birthdayTxtbox
            // 
            birthdayTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            birthdayTxtbox.Location = new Point(15, 115);
            birthdayTxtbox.Margin = new Padding(3, 2, 3, 2);
            birthdayTxtbox.Name = "birthdayTxtbox";
            birthdayTxtbox.PlaceholderText = "yyyy-MM-dd";
            birthdayTxtbox.Size = new Size(210, 29);
            birthdayTxtbox.TabIndex = 29;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(17, 34, 64);
            label10.Location = new Point(442, 92);
            label10.Name = "label10";
            label10.Size = new Size(59, 21);
            label10.TabIndex = 28;
            label10.Text = "Status:";
            // 
            // statusCmbBox
            // 
            statusCmbBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCmbBox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            statusCmbBox.FormattingEnabled = true;
            statusCmbBox.Items.AddRange(new object[] { "Outpatient", "Admitted", "Discharged" });
            statusCmbBox.Location = new Point(442, 114);
            statusCmbBox.Margin = new Padding(3, 2, 3, 2);
            statusCmbBox.Name = "statusCmbBox";
            statusCmbBox.Size = new Size(205, 29);
            statusCmbBox.TabIndex = 27;
            // 
            // bloodtypeCmbbox
            // 
            bloodtypeCmbbox.DropDownStyle = ComboBoxStyle.DropDownList;
            bloodtypeCmbbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bloodtypeCmbbox.FormattingEnabled = true;
            bloodtypeCmbbox.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            bloodtypeCmbbox.Location = new Point(354, 302);
            bloodtypeCmbbox.Margin = new Padding(3, 2, 3, 2);
            bloodtypeCmbbox.Name = "bloodtypeCmbbox";
            bloodtypeCmbbox.Size = new Size(293, 29);
            bloodtypeCmbbox.TabIndex = 26;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.FromArgb(17, 34, 64);
            label15.Location = new Point(12, 445);
            label15.Name = "label15";
            label15.Size = new Size(194, 25);
            label15.TabIndex = 25;
            label15.Text = "Medical Information";
            // 
            // medhistoryTxtbox
            // 
            medhistoryTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            medhistoryTxtbox.Location = new Point(12, 646);
            medhistoryTxtbox.Margin = new Padding(3, 2, 3, 2);
            medhistoryTxtbox.Multiline = true;
            medhistoryTxtbox.Name = "medhistoryTxtbox";
            medhistoryTxtbox.Size = new Size(274, 96);
            medhistoryTxtbox.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(17, 34, 64);
            label13.Location = new Point(12, 623);
            label13.Name = "label13";
            label13.Size = new Size(130, 21);
            label13.TabIndex = 20;
            label13.Text = "Medical History:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(17, 34, 64);
            label12.Location = new Point(327, 492);
            label12.Name = "label12";
            label12.Size = new Size(163, 21);
            label12.TabIndex = 19;
            label12.Text = "Current Medications:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(17, 34, 64);
            label11.Location = new Point(354, 279);
            label11.Name = "label11";
            label11.Size = new Size(97, 21);
            label11.TabIndex = 16;
            label11.Text = "Blood Type:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Red;
            label9.Location = new Point(12, 492);
            label9.Name = "label9";
            label9.Size = new Size(138, 21);
            label9.TabIndex = 14;
            label9.Text = "Allergies (ALERT):";
            // 
            // allergiesTxtbox
            // 
            allergiesTxtbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            allergiesTxtbox.Location = new Point(12, 515);
            allergiesTxtbox.Margin = new Padding(3, 2, 3, 2);
            allergiesTxtbox.Multiline = true;
            allergiesTxtbox.Name = "allergiesTxtbox";
            allergiesTxtbox.Size = new Size(274, 96);
            allergiesTxtbox.TabIndex = 13;
            // 
            // genderCmbBox
            // 
            genderCmbBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genderCmbBox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            genderCmbBox.FormattingEnabled = true;
            genderCmbBox.Items.AddRange(new object[] { "Male", "Female", "Other" });
            genderCmbBox.Location = new Point(236, 56);
            genderCmbBox.Margin = new Padding(3, 2, 3, 2);
            genderCmbBox.Name = "genderCmbBox";
            genderCmbBox.Size = new Size(86, 29);
            genderCmbBox.TabIndex = 6;
            genderCmbBox.SelectedIndexChanged += genderCmbBox_SelectedIndexChanged_1;
            // 
            // lblAssignedDoctor
            // 
            lblAssignedDoctor.AutoSize = true;
            lblAssignedDoctor.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedDoctor.ForeColor = Color.FromArgb(17, 34, 64);
            lblAssignedDoctor.Location = new Point(668, 562);
            lblAssignedDoctor.Name = "lblAssignedDoctor";
            lblAssignedDoctor.Size = new Size(137, 21);
            lblAssignedDoctor.TabIndex = 42;
            lblAssignedDoctor.Text = "Assigned Doctor:";
            // 
            // cboAssignedDoctor
            // 
            cboAssignedDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAssignedDoctor.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboAssignedDoctor.FormattingEnabled = true;
            cboAssignedDoctor.Location = new Point(820, 560);
            cboAssignedDoctor.Name = "cboAssignedDoctor";
            cboAssignedDoctor.Size = new Size(330, 28);
            cboAssignedDoctor.TabIndex = 43;
            cboAssignedDoctor.SelectedIndexChanged += cboAssignedDoctor_SelectedIndexChanged;
            // 
            // lblScheduleVisit
            // 
            lblScheduleVisit.AutoSize = true;
            lblScheduleVisit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScheduleVisit.ForeColor = Color.FromArgb(17, 34, 64);
            lblScheduleVisit.Location = new Point(668, 600);
            lblScheduleVisit.Name = "lblScheduleVisit";
            lblScheduleVisit.Size = new Size(136, 21);
            lblScheduleVisit.TabIndex = 44;
            lblScheduleVisit.Text = "Schedule of Visit:";
            // 
            // txtScheduleVisit
            // 
            txtScheduleVisit.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtScheduleVisit.Location = new Point(668, 625);
            txtScheduleVisit.Multiline = true;
            txtScheduleVisit.Name = "txtScheduleVisit";
            txtScheduleVisit.ReadOnly = true;
            txtScheduleVisit.ScrollBars = ScrollBars.Vertical;
            txtScheduleVisit.Size = new Size(435, 223);
            txtScheduleVisit.TabIndex = 45;
            // 
            // lblAdmissionRecord
            // 
            lblAdmissionRecord.AutoSize = true;
            lblAdmissionRecord.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdmissionRecord.ForeColor = Color.FromArgb(17, 34, 64);
            lblAdmissionRecord.Location = new Point(1124, 600);
            lblAdmissionRecord.Name = "lblAdmissionRecord";
            lblAdmissionRecord.Size = new Size(234, 21);
            lblAdmissionRecord.TabIndex = 46;
            lblAdmissionRecord.Text = "Admission / Discharge Record:";
            // 
            // txtAdmissionRecord
            // 
            txtAdmissionRecord.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAdmissionRecord.Location = new Point(1124, 625);
            txtAdmissionRecord.Multiline = true;
            txtAdmissionRecord.Name = "txtAdmissionRecord";
            txtAdmissionRecord.ReadOnly = true;
            txtAdmissionRecord.ScrollBars = ScrollBars.Vertical;
            txtAdmissionRecord.Size = new Size(435, 223);
            txtAdmissionRecord.TabIndex = 47;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // uc_PatientRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(txtAdmissionRecord);
            Controls.Add(lblAdmissionRecord);
            Controls.Add(txtScheduleVisit);
            Controls.Add(lblScheduleVisit);
            Controls.Add(cboAssignedDoctor);
            Controls.Add(lblAssignedDoctor);
            Controls.Add(panel1);
            Controls.Add(searchBtn);
            Controls.Add(textBox1);
            Controls.Add(patrecordDataGridView);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "uc_PatientRecords";
            Size = new Size(1585, 860);
            ((System.ComponentModel.ISupportInitialize)patrecordDataGridView).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView patrecordDataGridView;
        private TextBox textBox1;
        private Button searchBtn;
        private Label label2;
        private Label label3;
        private TextBox fullnameTxtbox;
        private Label label4;
        private TextBox contactnoTxtbox;
        private Label label5;
        private Label label6;
        private TextBox emrgncycontactpersonTxtbox;
        private Label label7;
        private TextBox textBox5;
        private Label label8;
        private Panel panel1;
        private Label label9;
        private TextBox allergiesTxtbox;
        private Label label11;
        private Label label12;
        private TextBox medhistoryTxtbox;
        private Label label13;
        private Label label15;
        private ComboBox bloodtypeCmbbox;
        private TextBox birthdayTxtbox;
        private Label label10;
        private ComboBox statusCmbBox;
        private Label label14;
        private Button deactivateBtn;
        private Button clearBtn;
        private Button updateBtn;
        private TextBox emrgncycontactnoTxtbox;
        private Label label17;
        private Label label16;
        private TextBox ageTxtbox;
        private ErrorProvider errorProvider1;
        private ComboBox genderCmbBox;
        private DataGridViewTextBoxColumn PatientIDColumn;
        private DataGridViewTextBoxColumn PatientNameColumn;
        private DataGridViewTextBoxColumn AgeColumn;
        private DataGridViewTextBoxColumn ContactNumberColumn;
        private TextBox currentmedTxtbox;
        private TextBox addressTxtbox;
        private Button button1;
        private Label lblAssignedDoctor;
        private ComboBox cboAssignedDoctor;
        private Label lblScheduleVisit;
        private TextBox txtScheduleVisit;
        private Label lblAdmissionRecord;
        private TextBox txtAdmissionRecord;
    }
}
