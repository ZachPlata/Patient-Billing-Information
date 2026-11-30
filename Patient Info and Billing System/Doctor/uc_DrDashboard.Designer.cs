namespace Patient_Info_and_Billing_System.Doctor
{
    partial class uc_DrDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            cardAssigned = new Panel();
            lblAssignedSub = new Label();
            lblAssignedCount = new Label();
            lblAssignedTitle = new Label();
            panelAssignedAccent = new Panel();
            cardCompleted = new Panel();
            lblCompletedSub = new Label();
            lblCompletedCount = new Label();
            lblCompletedTitle = new Label();
            panelCompletedAccent = new Panel();
            panelMain = new Panel();
            dgvAppointments = new DataGridView();
            btnRefresh = new Button();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            searchBtn = new Button();
            cardAssigned.SuspendLayout();
            cardCompleted.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // cardAssigned
            // 
            cardAssigned.BackColor = Color.White;
            cardAssigned.BorderStyle = BorderStyle.FixedSingle;
            cardAssigned.Controls.Add(lblAssignedSub);
            cardAssigned.Controls.Add(lblAssignedCount);
            cardAssigned.Controls.Add(lblAssignedTitle);
            cardAssigned.Controls.Add(panelAssignedAccent);
            cardAssigned.Location = new Point(20, 16);
            cardAssigned.Name = "cardAssigned";
            cardAssigned.Size = new Size(340, 120);
            cardAssigned.TabIndex = 0;
            // 
            // lblAssignedSub
            // 
            lblAssignedSub.AutoSize = true;
            lblAssignedSub.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAssignedSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblAssignedSub.Location = new Point(16, 92);
            lblAssignedSub.Name = "lblAssignedSub";
            lblAssignedSub.Size = new Size(176, 15);
            lblAssignedSub.TabIndex = 3;
            lblAssignedSub.Text = "Scheduled & active appointments";
            // 
            // lblAssignedCount
            // 
            lblAssignedCount.AutoSize = true;
            lblAssignedCount.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedCount.ForeColor = Color.FromArgb(17, 34, 64);
            lblAssignedCount.Location = new Point(14, 42);
            lblAssignedCount.Name = "lblAssignedCount";
            lblAssignedCount.Size = new Size(40, 47);
            lblAssignedCount.TabIndex = 2;
            lblAssignedCount.Text = "0";
            // 
            // lblAssignedTitle
            // 
            lblAssignedTitle.AutoSize = true;
            lblAssignedTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAssignedTitle.Location = new Point(16, 18);
            lblAssignedTitle.Name = "lblAssignedTitle";
            lblAssignedTitle.Size = new Size(173, 20);
            lblAssignedTitle.TabIndex = 1;
            lblAssignedTitle.Text = "Total Assigned Patients";
            // 
            // panelAssignedAccent
            // 
            panelAssignedAccent.BackColor = Color.FromArgb(37, 99, 235);
            panelAssignedAccent.Dock = DockStyle.Top;
            panelAssignedAccent.Location = new Point(0, 0);
            panelAssignedAccent.Name = "panelAssignedAccent";
            panelAssignedAccent.Size = new Size(338, 6);
            panelAssignedAccent.TabIndex = 0;
            // 
            // cardCompleted
            // 
            cardCompleted.BackColor = Color.White;
            cardCompleted.BorderStyle = BorderStyle.FixedSingle;
            cardCompleted.Controls.Add(lblCompletedSub);
            cardCompleted.Controls.Add(lblCompletedCount);
            cardCompleted.Controls.Add(lblCompletedTitle);
            cardCompleted.Controls.Add(panelCompletedAccent);
            cardCompleted.Location = new Point(380, 16);
            cardCompleted.Name = "cardCompleted";
            cardCompleted.Size = new Size(340, 120);
            cardCompleted.TabIndex = 1;
            // 
            // lblCompletedSub
            // 
            lblCompletedSub.AutoSize = true;
            lblCompletedSub.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCompletedSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedSub.Location = new Point(16, 92);
            lblCompletedSub.Name = "lblCompletedSub";
            lblCompletedSub.Size = new Size(125, 15);
            lblCompletedSub.TabIndex = 3;
            lblCompletedSub.Text = "Finished consultations";
            // 
            // lblCompletedCount
            // 
            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedCount.ForeColor = Color.FromArgb(17, 34, 64);
            lblCompletedCount.Location = new Point(14, 42);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new Size(40, 47);
            lblCompletedCount.TabIndex = 2;
            lblCompletedCount.Text = "0";
            // 
            // lblCompletedTitle
            // 
            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedTitle.Location = new Point(16, 18);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new Size(85, 20);
            lblCompletedTitle.TabIndex = 1;
            lblCompletedTitle.Text = "Completed";
            // 
            // panelCompletedAccent
            // 
            panelCompletedAccent.BackColor = Color.FromArgb(16, 185, 129);
            panelCompletedAccent.Dock = DockStyle.Top;
            panelCompletedAccent.Location = new Point(0, 0);
            panelCompletedAccent.Name = "panelCompletedAccent";
            panelCompletedAccent.Size = new Size(338, 6);
            panelCompletedAccent.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelMain.BackColor = Color.White;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(searchBtn);
            panelMain.Controls.Add(dgvAppointments);
            panelMain.Controls.Add(btnRefresh);
            panelMain.Controls.Add(cmbStatus);
            panelMain.Controls.Add(lblStatus);
            panelMain.Controls.Add(txtSearch);
            panelMain.Controls.Add(lblSearch);
            panelMain.Location = new Point(20, 154);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1391, 507);
            panelMain.TabIndex = 2;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(11, 27, 52);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(11, 27, 52);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAppointments.ColumnHeadersHeight = 36;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(38, 52, 73);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(38, 52, 73);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvAppointments.DefaultCellStyle = dataGridViewCellStyle4;
            dgvAppointments.EnableHeadersVisualStyles = false;
            dgvAppointments.Location = new Point(18, 60);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.RowTemplate.Height = 30;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(1353, 429);
            dgvAppointments.TabIndex = 5;
            dgvAppointments.CellDoubleClick += dgvAppointments_CellDoubleClick;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(741, 15);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(105, 30);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(585, 18);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 25);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(17, 34, 64);
            lblStatus.Location = new Point(492, 22);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(87, 17);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status Filter:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(144, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(17, 34, 64);
            lblSearch.Location = new Point(18, 22);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(130, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search (ID / Name):";
            // 
            // searchBtn
            // 
            searchBtn.BackColor = Color.FromArgb(37, 99, 235);
            searchBtn.FlatStyle = FlatStyle.Flat;
            searchBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            searchBtn.ForeColor = Color.White;
            searchBtn.Location = new Point(370, 15);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(116, 30);
            searchBtn.TabIndex = 6;
            searchBtn.Text = "Search";
            searchBtn.UseVisualStyleBackColor = false;
            searchBtn.Click += searchBtn_Click;
            // 
            // uc_DrDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 249, 246);
            Controls.Add(panelMain);
            Controls.Add(cardCompleted);
            Controls.Add(cardAssigned);
            Name = "uc_DrDashboard";
            Size = new Size(1431, 681);
            Load += DrDashboard_Load;
            cardAssigned.ResumeLayout(false);
            cardAssigned.PerformLayout();
            cardCompleted.ResumeLayout(false);
            cardCompleted.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel cardAssigned;
        private System.Windows.Forms.Panel panelAssignedAccent;
        private System.Windows.Forms.Label lblAssignedTitle;
        private System.Windows.Forms.Label lblAssignedCount;
        private System.Windows.Forms.Label lblAssignedSub;
        private System.Windows.Forms.Panel cardCompleted;
        private System.Windows.Forms.Panel panelCompletedAccent;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Label lblCompletedCount;
        private System.Windows.Forms.Label lblCompletedSub;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private Button searchBtn;
    }
}
