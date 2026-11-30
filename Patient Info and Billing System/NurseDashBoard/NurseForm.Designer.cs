namespace NurseDashBoard
{
    partial class Nurse
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlsidebar = new Panel();
            specializ_label = new Label();
            label1 = new Label();
            userLabel = new Label();
            panel3 = new Panel();
            LogOut = new Button();
            label3 = new Label();
            btn_shiftlog = new Button();
            btn_util = new Button();
            btn_ptntrec = new Button();
            btn_ptntreg = new Button();
            btn_nursedash = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            label10 = new Label();
            label5 = new Label();
            label6 = new Label();
            panelContent = new Panel();
            label4 = new Label();
            LABEL = new Label();
            panel1 = new Panel();
            label11 = new Label();
            label9 = new Label();
            label7 = new Label();
            timer = new Label();
            date = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            pnlsidebar.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panelContent.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlsidebar
            // 
            pnlsidebar.BackColor = Color.FromArgb(17, 34, 64);
            pnlsidebar.Controls.Add(specializ_label);
            pnlsidebar.Controls.Add(label1);
            pnlsidebar.Controls.Add(userLabel);
            pnlsidebar.Controls.Add(panel3);
            pnlsidebar.Controls.Add(LogOut);
            pnlsidebar.Controls.Add(label3);
            pnlsidebar.Controls.Add(btn_shiftlog);
            pnlsidebar.Controls.Add(btn_util);
            pnlsidebar.Controls.Add(btn_ptntrec);
            pnlsidebar.Controls.Add(btn_ptntreg);
            pnlsidebar.Controls.Add(btn_nursedash);
            pnlsidebar.Controls.Add(panel2);
            pnlsidebar.Dock = DockStyle.Left;
            pnlsidebar.Location = new Point(0, 0);
            pnlsidebar.Name = "pnlsidebar";
            pnlsidebar.Size = new Size(233, 791);
            pnlsidebar.TabIndex = 0;
            pnlsidebar.Paint += pnlsidebar_Paint;
            // 
            // specializ_label
            // 
            specializ_label.AutoSize = true;
            specializ_label.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            specializ_label.ForeColor = Color.White;
            specializ_label.Location = new Point(71, 42);
            specializ_label.Name = "specializ_label";
            specializ_label.Size = new Size(83, 15);
            specializ_label.TabIndex = 18;
            specializ_label.Text = "Specialization";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(16, 185, 129);
            label1.Location = new Point(74, 62);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 17;
            label1.Text = "STATUS";
            // 
            // userLabel
            // 
            userLabel.AutoSize = true;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(74, 25);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(77, 15);
            userLabel.TabIndex = 15;
            userLabel.Text = "User's Name";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 99, 235);
            panel3.Location = new Point(12, 25);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(56, 48);
            panel3.TabIndex = 16;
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
            LogOut.TabIndex = 14;
            LogOut.Text = "➜] Log Out";
            LogOut.TextAlign = ContentAlignment.MiddleLeft;
            LogOut.TextImageRelation = TextImageRelation.TextAboveImage;
            LogOut.UseVisualStyleBackColor = false;
            LogOut.Click += LogOut_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(100, 116, 139);
            label3.Location = new Point(0, 160);
            label3.Name = "label3";
            label3.Size = new Size(133, 19);
            label3.TabIndex = 9;
            label3.Text = "Nurse Workspaces";
            // 
            // btn_shiftlog
            // 
            btn_shiftlog.FlatAppearance.BorderSize = 0;
            btn_shiftlog.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btn_shiftlog.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btn_shiftlog.FlatStyle = FlatStyle.Flat;
            btn_shiftlog.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_shiftlog.ForeColor = SystemColors.ControlLight;
            btn_shiftlog.ImageAlign = ContentAlignment.BottomCenter;
            btn_shiftlog.Location = new Point(0, 320);
            btn_shiftlog.Name = "btn_shiftlog";
            btn_shiftlog.Size = new Size(266, 40);
            btn_shiftlog.TabIndex = 8;
            btn_shiftlog.Text = "Patient Appointment";
            btn_shiftlog.TextAlign = ContentAlignment.MiddleLeft;
            btn_shiftlog.UseVisualStyleBackColor = true;
            btn_shiftlog.Click += btn_shiftlog_Click;
            // 
            // btn_util
            // 
            btn_util.FlatAppearance.BorderSize = 0;
            btn_util.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btn_util.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btn_util.FlatStyle = FlatStyle.Flat;
            btn_util.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_util.ForeColor = SystemColors.ControlLight;
            btn_util.Location = new Point(0, 366);
            btn_util.Name = "btn_util";
            btn_util.Size = new Size(266, 40);
            btn_util.TabIndex = 5;
            btn_util.Text = "Utilization";
            btn_util.TextAlign = ContentAlignment.MiddleLeft;
            btn_util.UseVisualStyleBackColor = true;
            btn_util.Click += btn_util_Click;
            // 
            // btn_ptntrec
            // 
            btn_ptntrec.FlatAppearance.BorderSize = 0;
            btn_ptntrec.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btn_ptntrec.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btn_ptntrec.FlatStyle = FlatStyle.Flat;
            btn_ptntrec.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ptntrec.ForeColor = SystemColors.Control;
            btn_ptntrec.Location = new Point(0, 274);
            btn_ptntrec.Name = "btn_ptntrec";
            btn_ptntrec.Size = new Size(266, 40);
            btn_ptntrec.TabIndex = 3;
            btn_ptntrec.Text = "Patient Records";
            btn_ptntrec.TextAlign = ContentAlignment.MiddleLeft;
            btn_ptntrec.UseVisualStyleBackColor = true;
            btn_ptntrec.Click += btn_ptntrec_Click;
            // 
            // btn_ptntreg
            // 
            btn_ptntreg.FlatAppearance.BorderSize = 0;
            btn_ptntreg.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btn_ptntreg.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btn_ptntreg.FlatStyle = FlatStyle.Flat;
            btn_ptntreg.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ptntreg.ForeColor = SystemColors.Control;
            btn_ptntreg.Location = new Point(0, 228);
            btn_ptntreg.Name = "btn_ptntreg";
            btn_ptntreg.Size = new Size(266, 40);
            btn_ptntreg.TabIndex = 2;
            btn_ptntreg.Text = "Patient Registration";
            btn_ptntreg.TextAlign = ContentAlignment.MiddleLeft;
            btn_ptntreg.UseVisualStyleBackColor = true;
            btn_ptntreg.Click += btn_ptntreg_Click;
            // 
            // btn_nursedash
            // 
            btn_nursedash.FlatAppearance.BorderSize = 0;
            btn_nursedash.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btn_nursedash.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btn_nursedash.FlatStyle = FlatStyle.Flat;
            btn_nursedash.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_nursedash.ForeColor = SystemColors.Control;
            btn_nursedash.Location = new Point(0, 182);
            btn_nursedash.Name = "btn_nursedash";
            btn_nursedash.Size = new Size(266, 40);
            btn_nursedash.TabIndex = 1;
            btn_nursedash.Text = "Dashboard";
            btn_nursedash.TextAlign = ContentAlignment.MiddleLeft;
            btn_nursedash.UseMnemonic = false;
            btn_nursedash.UseVisualStyleBackColor = true;
            btn_nursedash.Click += btn_nursedash_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(10, 25, 47);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(0, 99);
            panel2.Name = "panel2";
            panel2.Size = new Size(236, 57);
            panel2.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(17, 34, 64);
            panel4.Controls.Add(label10);
            panel4.Location = new Point(12, 12);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(46, 35);
            panel4.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonHighlight;
            label10.Location = new Point(-4, -1);
            label10.Name = "label10";
            label10.Size = new Size(54, 37);
            label10.TabIndex = 23;
            label10.Text = "⚕️";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(100, 116, 139);
            label5.Location = new Point(63, 30);
            label5.Name = "label5";
            label5.Size = new Size(91, 19);
            label5.TabIndex = 9;
            label5.Text = "ERP SYSTEM";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(63, 9);
            label6.Name = "label6";
            label6.Size = new Size(109, 21);
            label6.TabIndex = 8;
            label6.Text = "METRO CARE";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(label4);
            panelContent.Location = new Point(257, 112);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1626, 917);
            panelContent.TabIndex = 1;
            panelContent.Paint += panelContent_Paint_2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(755, 448);
            label4.Name = "label4";
            label4.Size = new Size(116, 21);
            label4.TabIndex = 6;
            label4.Text = "METRO PEDIA";
            // 
            // LABEL
            // 
            LABEL.AllowDrop = true;
            LABEL.AutoSize = true;
            LABEL.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LABEL.ForeColor = Color.FromArgb(15, 23, 42);
            LABEL.Location = new Point(72, 25);
            LABEL.Name = "LABEL";
            LABEL.Size = new Size(311, 32);
            LABEL.TabIndex = 0;
            LABEL.Text = "NURSE CLINICAL STATION";
            LABEL.Click += LABEL_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 249, 246);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(timer);
            panel1.Controls.Add(date);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(LABEL);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(233, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1607, 94);
            panel1.TabIndex = 2;
            panel1.Tag = "🕒";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(12, 20);
            label11.Name = "label11";
            label11.Size = new Size(54, 37);
            label11.TabIndex = 24;
            label11.Text = "\U0001fa79";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            label11.Click += label11_Click;
            // 
            // label9
            // 
            label9.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(1214, 56);
            label9.Name = "label9";
            label9.Size = new Size(26, 17);
            label9.TabIndex = 18;
            label9.Text = "📅";
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(1459, 56);
            label7.Name = "label7";
            label7.Size = new Size(26, 17);
            label7.TabIndex = 17;
            label7.Text = "🕒";
            // 
            // timer
            // 
            timer.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            timer.Location = new Point(1486, 56);
            timer.Name = "timer";
            timer.Size = new Size(149, 17);
            timer.TabIndex = 13;
            timer.Text = "Time";
            // 
            // date
            // 
            date.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            date.Location = new Point(1246, 56);
            date.Name = "date";
            date.Size = new Size(207, 17);
            date.TabIndex = 12;
            date.Text = "Date";
            date.Click += date_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(12, 75);
            label2.Name = "label2";
            label2.Size = new Size(319, 17);
            label2.TabIndex = 3;
            label2.Text = "Health / Clinical Diagnosis / Medical Prescriptions";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Nurse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1840, 791);
            Controls.Add(panel1);
            Controls.Add(panelContent);
            Controls.Add(pnlsidebar);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Nurse";
            Text = "Nurse";
            WindowState = FormWindowState.Maximized;
            pnlsidebar.ResumeLayout(false);
            pnlsidebar.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlsidebar;
        private Button button4;
        private Button btn_ptntrec;
        private Button btn_ptntreg;
        private Button btn_nursedash;
        private Panel panel2;
        private Button btn_util;
        private Panel panelContent;
        private Label LABEL;
        private Panel panel1;
        private Label label2;
        private Button shft_log;
        private Button btn_shftlog;
        private Button btn_4;
        private Button button1;
        private Button btn_shiftlog;
        private Panel panel7;
        private Label timer;
        private Panel panel6;
        private Label date;
        private System.Windows.Forms.Timer timer1;
        private Label label4;
        private Label label3;
        private Panel panel4;
        private Label label5;
        private Label label6;
        private Button LogOut;
        private Label label7;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label1;
        public Label userLabel;
        private Panel panel3;
        public Label specializ_label;
    }
}
