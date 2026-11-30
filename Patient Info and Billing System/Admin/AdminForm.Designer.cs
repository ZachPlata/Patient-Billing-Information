namespace Patient_Info_and_Billing_System.Admin
{
    partial class AdminForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Header = new Panel();
            label11 = new Label();
            label9 = new Label();
            label2 = new Label();
            timer = new Label();
            date = new Label();
            label7 = new Label();
            label6 = new Label();
            SideNavBar = new Panel();
            LogOut = new Button();
            btnALAT = new Button();
            label3 = new Label();
            userLabel = new Label();
            panel3 = new Panel();
            btnAdminDashboard = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel4 = new Panel();
            label12 = new Label();
            label10 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnClncDtSet = new Button();
            btnUserManagement = new Button();
            btnRoomDoctors = new Button();
            btnAssignRoom = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            panelContent = new Panel();
            Header.SuspendLayout();
            SideNavBar.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // Header
            // 
            Header.BackColor = Color.FromArgb(250, 249, 246);
            Header.Controls.Add(label11);
            Header.Controls.Add(label9);
            Header.Controls.Add(label2);
            Header.Controls.Add(timer);
            Header.Controls.Add(date);
            Header.Controls.Add(label7);
            Header.Controls.Add(label6);
            Header.Dock = DockStyle.Top;
            Header.ImeMode = ImeMode.Off;
            Header.Location = new Point(233, 0);
            Header.Margin = new Padding(3, 2, 3, 2);
            Header.Name = "Header";
            Header.Size = new Size(1647, 94);
            Header.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(19, 20);
            label11.Name = "label11";
            label11.Size = new Size(47, 32);
            label11.TabIndex = 21;
            label11.Text = "🛡️";
            label11.Click += label11_Click;
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(1213, 54);
            label9.Name = "label9";
            label9.Size = new Size(26, 17);
            label9.TabIndex = 20;
            label9.Text = "📅";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1453, 56);
            label2.Name = "label2";
            label2.Size = new Size(26, 17);
            label2.TabIndex = 18;
            label2.Text = "🕒";
            // 
            // timer
            // 
            timer.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            timer.Location = new Point(1485, 56);
            timer.Name = "timer";
            timer.Size = new Size(149, 17);
            timer.TabIndex = 3;
            timer.Text = "Time";
            // 
            // date
            // 
            date.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            date.Location = new Point(1245, 56);
            date.Name = "date";
            date.Size = new Size(207, 17);
            date.TabIndex = 2;
            date.Text = "Date";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.AppWorkspace;
            label7.Location = new Point(3, 56);
            label7.Name = "label7";
            label7.Size = new Size(405, 19);
            label7.TabIndex = 9;
            label7.Text = " User Management / Access Control / System Configuration";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(15, 23, 42);
            label6.Location = new Point(61, 23);
            label6.Name = "label6";
            label6.Size = new Size(322, 32);
            label6.TabIndex = 6;
            label6.Text = "ADMINISTRATIVE STATION";
            // 
            // SideNavBar
            // 
            SideNavBar.BackColor = Color.FromArgb(17, 34, 64);
            SideNavBar.Controls.Add(LogOut);
            SideNavBar.Controls.Add(btnAssignRoom);
            SideNavBar.Controls.Add(btnRoomDoctors);
            SideNavBar.Controls.Add(btnALAT);
            SideNavBar.Controls.Add(label3);
            SideNavBar.Controls.Add(userLabel);
            SideNavBar.Controls.Add(panel3);
            SideNavBar.Controls.Add(btnAdminDashboard);
            SideNavBar.Controls.Add(label1);
            SideNavBar.Controls.Add(panel1);
            SideNavBar.Controls.Add(btnClncDtSet);
            SideNavBar.Controls.Add(btnUserManagement);
            SideNavBar.Dock = DockStyle.Left;
            SideNavBar.Location = new Point(0, 0);
            SideNavBar.Margin = new Padding(3, 2, 3, 2);
            SideNavBar.Name = "SideNavBar";
            SideNavBar.Size = new Size(233, 791);
            SideNavBar.TabIndex = 3;
            SideNavBar.Paint += SideNavBar_Paint;
            // 
            // LogOut
            // 
            LogOut.BackColor = Color.DarkRed;
            LogOut.Dock = DockStyle.Bottom;
            LogOut.FlatAppearance.BorderSize = 0;
            LogOut.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            LogOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            LogOut.FlatStyle = FlatStyle.Flat;
            LogOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LogOut.ForeColor = SystemColors.ButtonHighlight;
            LogOut.Location = new Point(0, 751);
            LogOut.Name = "LogOut";
            LogOut.Size = new Size(233, 40);
            LogOut.TabIndex = 15;
            LogOut.Text = "➜] Log Out";
            LogOut.TextAlign = ContentAlignment.MiddleLeft;
            LogOut.TextImageRelation = TextImageRelation.TextAboveImage;
            LogOut.UseVisualStyleBackColor = false;
            LogOut.Click += LogOut_Click_1;
            // 
            // btnALAT
            // 
            btnALAT.FlatAppearance.BorderSize = 0;
            btnALAT.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnALAT.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnALAT.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnALAT.FlatStyle = FlatStyle.Flat;
            btnALAT.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnALAT.ForeColor = Color.White;
            btnALAT.Location = new Point(3, 290);
            btnALAT.Margin = new Padding(3, 2, 3, 2);
            btnALAT.Name = "btnALAT";
            btnALAT.Size = new Size(233, 30);
            btnALAT.TabIndex = 7;
            btnALAT.Text = "Access Logs and Audit Trails";
            btnALAT.TextAlign = ContentAlignment.MiddleLeft;
            btnALAT.UseVisualStyleBackColor = true;
            btnALAT.Click += btnALAT_Click;
            // 
            // btnRoomDoctors
            // 
            btnRoomDoctors.FlatAppearance.BorderSize = 0;
            btnRoomDoctors.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnRoomDoctors.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnRoomDoctors.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnRoomDoctors.FlatStyle = FlatStyle.Flat;
            btnRoomDoctors.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomDoctors.ForeColor = Color.White;
            btnRoomDoctors.Location = new Point(3, 326);
            btnRoomDoctors.Margin = new Padding(3, 2, 3, 2);
            btnRoomDoctors.Name = "btnRoomDoctors";
            btnRoomDoctors.Size = new Size(233, 30);
            btnRoomDoctors.TabIndex = 22;
            btnRoomDoctors.Text = "Room Doctors";
            btnRoomDoctors.TextAlign = ContentAlignment.MiddleLeft;
            btnRoomDoctors.UseVisualStyleBackColor = true;
            btnRoomDoctors.Click += btnRoomDoctors_Click;
            // 
            // btnAssignRoom
            // 
            btnAssignRoom.FlatAppearance.BorderSize = 0;
            btnAssignRoom.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnAssignRoom.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnAssignRoom.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnAssignRoom.FlatStyle = FlatStyle.Flat;
            btnAssignRoom.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignRoom.ForeColor = Color.White;
            btnAssignRoom.Location = new Point(3, 362);
            btnAssignRoom.Margin = new Padding(3, 2, 3, 2);
            btnAssignRoom.Name = "btnAssignRoom";
            btnAssignRoom.Size = new Size(233, 30);
            btnAssignRoom.TabIndex = 23;
            btnAssignRoom.Text = "Assign Room";
            btnAssignRoom.TextAlign = ContentAlignment.MiddleLeft;
            btnAssignRoom.UseVisualStyleBackColor = true;
            btnAssignRoom.Click += btnAssignRoom_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(16, 185, 129);
            label3.Location = new Point(74, 54);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 6;
            label3.Text = "STATUS";
            // 
            // userLabel
            // 
            userLabel.AutoSize = true;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(74, 34);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(77, 15);
            userLabel.TabIndex = 5;
            userLabel.Text = "User's Name";
            userLabel.Click += userLabel_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 99, 235);
            panel3.Location = new Point(12, 23);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(56, 48);
            panel3.TabIndex = 5;
            // 
            // btnAdminDashboard
            // 
            btnAdminDashboard.FlatAppearance.BorderSize = 0;
            btnAdminDashboard.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnAdminDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnAdminDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnAdminDashboard.FlatStyle = FlatStyle.Flat;
            btnAdminDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminDashboard.ForeColor = Color.White;
            btnAdminDashboard.Location = new Point(3, 186);
            btnAdminDashboard.Margin = new Padding(3, 2, 3, 2);
            btnAdminDashboard.Name = "btnAdminDashboard";
            btnAdminDashboard.Size = new Size(233, 30);
            btnAdminDashboard.TabIndex = 0;
            btnAdminDashboard.Text = "Dashboard";
            btnAdminDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminDashboard.UseVisualStyleBackColor = true;
            btnAdminDashboard.Click += btnAdminDashboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(6, 159);
            label1.Name = "label1";
            label1.Size = new Size(192, 19);
            label1.TabIndex = 4;
            label1.Text = "Administrative Workspaces";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 25, 47);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 98);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(233, 57);
            panel1.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(17, 34, 64);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label10);
            panel4.Location = new Point(12, 12);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(46, 35);
            panel4.TabIndex = 7;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Location = new Point(-4, -1);
            label12.Name = "label12";
            label12.Size = new Size(54, 37);
            label12.TabIndex = 23;
            label12.Text = "⚕️";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonHighlight;
            label10.Location = new Point(-6, -2);
            label10.Name = "label10";
            label10.Size = new Size(54, 37);
            label10.TabIndex = 22;
            label10.Text = "⚕️";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            label10.Click += label10_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(100, 116, 139);
            label5.Location = new Point(63, 30);
            label5.Name = "label5";
            label5.Size = new Size(91, 19);
            label5.TabIndex = 6;
            label5.Text = "ERP SYSTEM";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(63, 9);
            label4.Name = "label4";
            label4.Size = new Size(109, 21);
            label4.TabIndex = 5;
            label4.Text = "METRO CARE";
            // 
            // btnClncDtSet
            // 
            btnClncDtSet.FlatAppearance.BorderSize = 0;
            btnClncDtSet.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnClncDtSet.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnClncDtSet.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnClncDtSet.FlatStyle = FlatStyle.Flat;
            btnClncDtSet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClncDtSet.ForeColor = Color.White;
            btnClncDtSet.Location = new Point(3, 255);
            btnClncDtSet.Margin = new Padding(3, 2, 3, 2);
            btnClncDtSet.Name = "btnClncDtSet";
            btnClncDtSet.Size = new Size(233, 30);
            btnClncDtSet.TabIndex = 2;
            btnClncDtSet.Text = "Clinic and Data Setups";
            btnClncDtSet.TextAlign = ContentAlignment.MiddleLeft;
            btnClncDtSet.UseVisualStyleBackColor = true;
            btnClncDtSet.Click += btnClncDtSet_Click;
            // 
            // btnUserManagement
            // 
            btnUserManagement.FlatAppearance.BorderSize = 0;
            btnUserManagement.FlatAppearance.CheckedBackColor = Color.FromArgb(37, 99, 235);
            btnUserManagement.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnUserManagement.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnUserManagement.FlatStyle = FlatStyle.Flat;
            btnUserManagement.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserManagement.ForeColor = Color.White;
            btnUserManagement.Location = new Point(3, 221);
            btnUserManagement.Margin = new Padding(3, 2, 3, 2);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(233, 30);
            btnUserManagement.TabIndex = 1;
            btnUserManagement.Text = "User Management";
            btnUserManagement.TextAlign = ContentAlignment.MiddleLeft;
            btnUserManagement.UseVisualStyleBackColor = true;
            btnUserManagement.Click += btnUserManagement_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // panelContent
            // 
            panelContent.AutoSize = true;
            panelContent.BackColor = Color.FromArgb(250, 249, 246);
            panelContent.Location = new Point(271, 128);
            panelContent.Margin = new Padding(3, 2, 3, 2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1585, 860);
            panelContent.TabIndex = 4;
            panelContent.Paint += panelContent_Paint;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1880, 791);
            Controls.Add(panelContent);
            Controls.Add(Header);
            Controls.Add(SideNavBar);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AdminForm";
            Text = "Admin";
            WindowState = FormWindowState.Maximized;
            Load += AdminForm_Load;
            Header.ResumeLayout(false);
            Header.PerformLayout();
            SideNavBar.ResumeLayout(false);
            SideNavBar.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel Header;
        private Panel panel7;
        private Label timer;
        private Panel panel6;
        private Label date;
        private Label label7;
        private Panel panel5;
        private Label label6;
        private Panel SideNavBar;
        private Label label3;
        private Panel panel3;
        private Button btnAdminDashboard;
        private Label label1;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private Button btnClncDtSet;
        private Button btnUserManagement;
        private Button btnALAT;
        private Button btnRoomDoctors;
        private Button btnAssignRoom;
        private System.Windows.Forms.Timer timer1;
        private Panel panelContent;
        private Panel panel2;
        public Label userLabel;
        private Button LogOut;
        private Label label2;
        private Label label10;
        private Label label9;
        private Label label11;
        private Panel panel4;
        private Label label12;
    }
}