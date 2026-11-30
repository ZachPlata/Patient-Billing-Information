namespace Patient_Info_and_Billing_System.Doctor
{
    partial class DrDashboard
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            cardAssigned = new System.Windows.Forms.Panel();
            lblAssignedSub = new System.Windows.Forms.Label();
            lblAssignedCount = new System.Windows.Forms.Label();
            lblAssignedTitle = new System.Windows.Forms.Label();
            panelAssignedAccent = new System.Windows.Forms.Panel();
            cardCompleted = new System.Windows.Forms.Panel();
            lblCompletedSub = new System.Windows.Forms.Label();
            lblCompletedCount = new System.Windows.Forms.Label();
            lblCompletedTitle = new System.Windows.Forms.Label();
            panelCompletedAccent = new System.Windows.Forms.Panel();
            panelMain = new System.Windows.Forms.Panel();
            btnRefresh = new System.Windows.Forms.Button();
            cmbStatus = new System.Windows.Forms.ComboBox();
            lblStatus = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            lblSearch = new System.Windows.Forms.Label();
            dgvAppointments = new System.Windows.Forms.DataGridView();
            cardAssigned.SuspendLayout();
            cardCompleted.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // cardAssigned
            // 
            cardAssigned.BackColor = System.Drawing.Color.White;
            cardAssigned.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardAssigned.Controls.Add(lblAssignedSub);
            cardAssigned.Controls.Add(lblAssignedCount);
            cardAssigned.Controls.Add(lblAssignedTitle);
            cardAssigned.Controls.Add(panelAssignedAccent);
            cardAssigned.Location = new System.Drawing.Point(20, 16);
            cardAssigned.Name = "cardAssigned";
            cardAssigned.Size = new System.Drawing.Size(340, 120);
            cardAssigned.TabIndex = 0;
            // 
            // panelAssignedAccent
            // 
            panelAssignedAccent.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            panelAssignedAccent.Dock = System.Windows.Forms.DockStyle.Top;
            panelAssignedAccent.Location = new System.Drawing.Point(0, 0);
            panelAssignedAccent.Name = "panelAssignedAccent";
            panelAssignedAccent.Size = new System.Drawing.Size(338, 6);
            panelAssignedAccent.TabIndex = 0;
            // 
            // lblAssignedTitle
            // 
            lblAssignedTitle.AutoSize = true;
            lblAssignedTitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblAssignedTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblAssignedTitle.Location = new System.Drawing.Point(16, 18);
            lblAssignedTitle.Name = "lblAssignedTitle";
            lblAssignedTitle.Size = new System.Drawing.Size(188, 20);
            lblAssignedTitle.TabIndex = 1;
            lblAssignedTitle.Text = "Total Assigned Patients";
            // 
            // lblAssignedCount
            // 
            lblAssignedCount.AutoSize = true;
            lblAssignedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblAssignedCount.ForeColor = System.Drawing.Color.FromArgb(17, 34, 64);
            lblAssignedCount.Location = new System.Drawing.Point(14, 42);
            lblAssignedCount.Name = "lblAssignedCount";
            lblAssignedCount.Size = new System.Drawing.Size(42, 47);
            lblAssignedCount.TabIndex = 2;
            lblAssignedCount.Text = "0";
            // 
            // lblAssignedSub
            // 
            lblAssignedSub.AutoSize = true;
            lblAssignedSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblAssignedSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblAssignedSub.Location = new System.Drawing.Point(16, 92);
            lblAssignedSub.Name = "lblAssignedSub";
            lblAssignedSub.Size = new System.Drawing.Size(186, 15);
            lblAssignedSub.TabIndex = 3;
            lblAssignedSub.Text = "Scheduled & active appointments";
            // 
            // cardCompleted
            // 
            cardCompleted.BackColor = System.Drawing.Color.White;
            cardCompleted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardCompleted.Controls.Add(lblCompletedSub);
            cardCompleted.Controls.Add(lblCompletedCount);
            cardCompleted.Controls.Add(lblCompletedTitle);
            cardCompleted.Controls.Add(panelCompletedAccent);
            cardCompleted.Location = new System.Drawing.Point(380, 16);
            cardCompleted.Name = "cardCompleted";
            cardCompleted.Size = new System.Drawing.Size(340, 120);
            cardCompleted.TabIndex = 1;
            // 
            // panelCompletedAccent
            // 
            panelCompletedAccent.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            panelCompletedAccent.Dock = System.Windows.Forms.DockStyle.Top;
            panelCompletedAccent.Location = new System.Drawing.Point(0, 0);
            panelCompletedAccent.Name = "panelCompletedAccent";
            panelCompletedAccent.Size = new System.Drawing.Size(338, 6);
            panelCompletedAccent.TabIndex = 0;
            // 
            // lblCompletedTitle
            // 
            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCompletedTitle.Location = new System.Drawing.Point(16, 18);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new System.Drawing.Size(91, 20);
            lblCompletedTitle.TabIndex = 1;
            lblCompletedTitle.Text = "Completed";
            // 
            // lblCompletedCount
            // 
            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCompletedCount.ForeColor = System.Drawing.Color.FromArgb(17, 34, 64);
            lblCompletedCount.Location = new System.Drawing.Point(14, 42);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new System.Drawing.Size(42, 47);
            lblCompletedCount.TabIndex = 2;
            lblCompletedCount.Text = "0";
            // 
            // lblCompletedSub
            // 
            lblCompletedSub.AutoSize = true;
            lblCompletedSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCompletedSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCompletedSub.Location = new System.Drawing.Point(16, 92);
            lblCompletedSub.Name = "lblCompletedSub";
            lblCompletedSub.Size = new System.Drawing.Size(134, 15);
            lblCompletedSub.TabIndex = 3;
            lblCompletedSub.Text = "Finished consultations";
            // 
            // panelMain
            // 
            panelMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            panelMain.BackColor = System.Drawing.Color.White;
            panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelMain.Controls.Add(dgvAppointments);
            panelMain.Controls.Add(btnRefresh);
            panelMain.Controls.Add(cmbStatus);
            panelMain.Controls.Add(lblStatus);
            panelMain.Controls.Add(txtSearch);
            panelMain.Controls.Add(lblSearch);
            panelMain.Location = new System.Drawing.Point(20, 154);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(1391, 507);
            panelMain.TabIndex = 2;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblSearch.ForeColor = System.Drawing.Color.FromArgb(17, 34, 64);
            lblSearch.Location = new System.Drawing.Point(18, 22);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new System.Drawing.Size(119, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search (ID / Name):";
            // 
            // txtSearch
            // 
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtSearch.Location = new System.Drawing.Point(144, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(220, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(17, 34, 64);
            lblStatus.Location = new System.Drawing.Point(384, 22);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(83, 17);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status Filter:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new System.Drawing.Point(474, 18);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(150, 25);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Location = new System.Drawing.Point(640, 16);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(105, 30);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(11, 27, 52);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(11, 27, 52);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvAppointments.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvAppointments.ColumnHeadersHeight = 36;
            dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(38, 52, 73);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 235, 250);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 52, 73);
            rowStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvAppointments.DefaultCellStyle = rowStyle;
            dgvAppointments.EnableHeadersVisualStyles = false;
            dgvAppointments.Location = new System.Drawing.Point(18, 60);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.RowTemplate.Height = 30;
            dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new System.Drawing.Size(1353, 429);
            dgvAppointments.TabIndex = 5;
            // 
            // DrDashboard
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.FromArgb(250, 249, 246);
            Controls.Add(panelMain);
            Controls.Add(cardCompleted);
            Controls.Add(cardAssigned);
            Name = "DrDashboard";
            Size = new System.Drawing.Size(1431, 681);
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
    }
}
