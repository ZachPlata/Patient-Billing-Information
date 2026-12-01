namespace Patient_Info_and_Billing_System.BillingStaff
{
    partial class uc_BillingDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelCard1 = new Panel();
            panelAccent1 = new Panel();
            lblUnpaidBills = new Label();
            lblCardTitle1 = new Label();
            panelCard2 = new Panel();
            panelAccent2 = new Panel();
            lblPartialBills = new Label();
            lblCardTitle2 = new Label();
            panelCard3 = new Panel();
            panelAccent3 = new Panel();
            lblPaidToday = new Label();
            lblCardTitle3 = new Label();
            panelCard4 = new Panel();
            panelAccent4 = new Panel();
            lblTotalBalance = new Label();
            lblCardTitle4 = new Label();
            panelTableCard = new Panel();
            dgvBillingOverview = new DataGridView();
            btnRefresh = new Button();
            btnSearch = new Button();
            cmbStatus = new ComboBox();
            txtSearch = new TextBox();
            lblTableTitle = new Label();
            panelHeader.SuspendLayout();
            panelCard1.SuspendLayout();
            panelCard2.SuspendLayout();
            panelCard3.SuspendLayout();
            panelCard4.SuspendLayout();
            panelTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBillingOverview).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(20, 16);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1545, 76);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 45);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(372, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Overview of pending bills, daily collections, and billing records";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(17, 34, 64);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(238, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BILLING DASHBOARD";
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.White;
            panelCard1.Controls.Add(panelAccent1);
            panelCard1.Controls.Add(lblUnpaidBills);
            panelCard1.Controls.Add(lblCardTitle1);
            panelCard1.Location = new Point(20, 108);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(370, 120);
            panelCard1.TabIndex = 1;
            // 
            // panelAccent1
            // 
            panelAccent1.BackColor = Color.FromArgb(220, 38, 38);
            panelAccent1.Dock = DockStyle.Left;
            panelAccent1.Location = new Point(0, 0);
            panelAccent1.Name = "panelAccent1";
            panelAccent1.Size = new Size(6, 120);
            panelAccent1.TabIndex = 0;
            // 
            // lblUnpaidBills
            // 
            lblUnpaidBills.AutoSize = true;
            lblUnpaidBills.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnpaidBills.ForeColor = Color.FromArgb(220, 38, 38);
            lblUnpaidBills.Location = new Point(20, 48);
            lblUnpaidBills.Name = "lblUnpaidBills";
            lblUnpaidBills.Size = new Size(38, 45);
            lblUnpaidBills.TabIndex = 2;
            lblUnpaidBills.Text = "0";
            // 
            // lblCardTitle1
            // 
            lblCardTitle1.AutoSize = true;
            lblCardTitle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardTitle1.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTitle1.Location = new Point(22, 18);
            lblCardTitle1.Name = "lblCardTitle1";
            lblCardTitle1.Size = new Size(101, 19);
            lblCardTitle1.TabIndex = 1;
            lblCardTitle1.Text = "UNPAID BILLS";
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.White;
            panelCard2.Controls.Add(panelAccent2);
            panelCard2.Controls.Add(lblPartialBills);
            panelCard2.Controls.Add(lblCardTitle2);
            panelCard2.Location = new Point(412, 108);
            panelCard2.Name = "panelCard2";
            panelCard2.Size = new Size(370, 120);
            panelCard2.TabIndex = 2;
            // 
            // panelAccent2
            // 
            panelAccent2.BackColor = Color.FromArgb(217, 119, 6);
            panelAccent2.Dock = DockStyle.Left;
            panelAccent2.Location = new Point(0, 0);
            panelAccent2.Name = "panelAccent2";
            panelAccent2.Size = new Size(6, 120);
            panelAccent2.TabIndex = 0;
            // 
            // lblPartialBills
            // 
            lblPartialBills.AutoSize = true;
            lblPartialBills.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPartialBills.ForeColor = Color.FromArgb(217, 119, 6);
            lblPartialBills.Location = new Point(20, 48);
            lblPartialBills.Name = "lblPartialBills";
            lblPartialBills.Size = new Size(38, 45);
            lblPartialBills.TabIndex = 2;
            lblPartialBills.Text = "0";
            // 
            // lblCardTitle2
            // 
            lblCardTitle2.AutoSize = true;
            lblCardTitle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardTitle2.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTitle2.Location = new Point(22, 18);
            lblCardTitle2.Name = "lblCardTitle2";
            lblCardTitle2.Size = new Size(116, 19);
            lblCardTitle2.TabIndex = 1;
            lblCardTitle2.Text = "PARTIALLY PAID";
            // 
            // panelCard3
            // 
            panelCard3.BackColor = Color.White;
            panelCard3.Controls.Add(panelAccent3);
            panelCard3.Controls.Add(lblPaidToday);
            panelCard3.Controls.Add(lblCardTitle3);
            panelCard3.Location = new Point(804, 108);
            panelCard3.Name = "panelCard3";
            panelCard3.Size = new Size(370, 120);
            panelCard3.TabIndex = 3;
            // 
            // panelAccent3
            // 
            panelAccent3.BackColor = Color.FromArgb(16, 185, 129);
            panelAccent3.Dock = DockStyle.Left;
            panelAccent3.Location = new Point(0, 0);
            panelAccent3.Name = "panelAccent3";
            panelAccent3.Size = new Size(6, 120);
            panelAccent3.TabIndex = 0;
            // 
            // lblPaidToday
            // 
            lblPaidToday.AutoSize = true;
            lblPaidToday.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidToday.ForeColor = Color.FromArgb(16, 185, 129);
            lblPaidToday.Location = new Point(20, 50);
            lblPaidToday.Name = "lblPaidToday";
            lblPaidToday.Size = new Size(104, 41);
            lblPaidToday.TabIndex = 2;
            lblPaidToday.Text = "₱ 0.00";
            // 
            // lblCardTitle3
            // 
            lblCardTitle3.AutoSize = true;
            lblCardTitle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardTitle3.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTitle3.Location = new Point(22, 18);
            lblCardTitle3.Name = "lblCardTitle3";
            lblCardTitle3.Size = new Size(134, 19);
            lblCardTitle3.TabIndex = 1;
            lblCardTitle3.Text = "COLLECTED TODAY";
            // 
            // panelCard4
            // 
            panelCard4.BackColor = Color.White;
            panelCard4.Controls.Add(panelAccent4);
            panelCard4.Controls.Add(lblTotalBalance);
            panelCard4.Controls.Add(lblCardTitle4);
            panelCard4.Location = new Point(1195, 108);
            panelCard4.Name = "panelCard4";
            panelCard4.Size = new Size(370, 120);
            panelCard4.TabIndex = 4;
            // 
            // panelAccent4
            // 
            panelAccent4.BackColor = Color.FromArgb(37, 99, 235);
            panelAccent4.Dock = DockStyle.Left;
            panelAccent4.Location = new Point(0, 0);
            panelAccent4.Name = "panelAccent4";
            panelAccent4.Size = new Size(6, 120);
            panelAccent4.TabIndex = 0;
            // 
            // lblTotalBalance
            // 
            lblTotalBalance.AutoSize = true;
            lblTotalBalance.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBalance.ForeColor = Color.FromArgb(37, 99, 235);
            lblTotalBalance.Location = new Point(20, 50);
            lblTotalBalance.Name = "lblTotalBalance";
            lblTotalBalance.Size = new Size(104, 41);
            lblTotalBalance.TabIndex = 2;
            lblTotalBalance.Text = "₱ 0.00";
            // 
            // lblCardTitle4
            // 
            lblCardTitle4.AutoSize = true;
            lblCardTitle4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardTitle4.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardTitle4.Location = new Point(22, 18);
            lblCardTitle4.Name = "lblCardTitle4";
            lblCardTitle4.Size = new Size(176, 19);
            lblCardTitle4.TabIndex = 1;
            lblCardTitle4.Text = "OUTSTANDING BALANCE";
            // 
            // panelTableCard
            // 
            panelTableCard.BackColor = Color.White;
            panelTableCard.Controls.Add(dgvBillingOverview);
            panelTableCard.Controls.Add(btnRefresh);
            panelTableCard.Controls.Add(btnSearch);
            panelTableCard.Controls.Add(cmbStatus);
            panelTableCard.Controls.Add(txtSearch);
            panelTableCard.Controls.Add(lblTableTitle);
            panelTableCard.Location = new Point(20, 244);
            panelTableCard.Name = "panelTableCard";
            panelTableCard.Size = new Size(1545, 596);
            panelTableCard.TabIndex = 5;
            // 
            // dgvBillingOverview
            // 
            dgvBillingOverview.AllowUserToAddRows = false;
            dgvBillingOverview.AllowUserToDeleteRows = false;
            dgvBillingOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBillingOverview.BackgroundColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(17, 34, 64);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(17, 34, 64);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBillingOverview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBillingOverview.ColumnHeadersHeight = 36;
            dgvBillingOverview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBillingOverview.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBillingOverview.EnableHeadersVisualStyles = false;
            dgvBillingOverview.Location = new Point(20, 54);
            dgvBillingOverview.Name = "dgvBillingOverview";
            dgvBillingOverview.ReadOnly = true;
            dgvBillingOverview.RowHeadersVisible = false;
            dgvBillingOverview.RowTemplate.Height = 32;
            dgvBillingOverview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBillingOverview.Size = new Size(1505, 522);
            dgvBillingOverview.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1435, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 28);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(16, 185, 129);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1335, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 28);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "All", "Unpaid", "Partial", "Paid", "Cancelled" });
            cmbStatus.Location = new Point(1175, 15);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 25);
            cmbStatus.TabIndex = 2;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(925, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search bill ID or patient...";
            txtSearch.Size = new Size(240, 25);
            txtSearch.TabIndex = 1;
            // 
            // lblTableTitle
            // 
            lblTableTitle.AutoSize = true;
            lblTableTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTableTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblTableTitle.Location = new Point(20, 18);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(137, 21);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "Billing Overview";
            // 
            // uc_BillingDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 248, 252);
            Controls.Add(panelTableCard);
            Controls.Add(panelCard4);
            Controls.Add(panelCard3);
            Controls.Add(panelCard2);
            Controls.Add(panelCard1);
            Controls.Add(panelHeader);
            Name = "uc_BillingDashboard";
            Size = new Size(1585, 860);
            Load += uc_BillingDashboard_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            panelCard3.ResumeLayout(false);
            panelCard3.PerformLayout();
            panelCard4.ResumeLayout(false);
            panelCard4.PerformLayout();
            panelTableCard.ResumeLayout(false);
            panelTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBillingOverview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelCard1;
        private Panel panelAccent1;
        private Label lblCardTitle1;
        private Label lblUnpaidBills;
        private Panel panelCard2;
        private Panel panelAccent2;
        private Label lblCardTitle2;
        private Label lblPartialBills;
        private Panel panelCard3;
        private Panel panelAccent3;
        private Label lblCardTitle3;
        private Label lblPaidToday;
        private Panel panelCard4;
        private Panel panelAccent4;
        private Label lblCardTitle4;
        private Label lblTotalBalance;
        private Panel panelTableCard;
        private Label lblTableTitle;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Button btnSearch;
        private Button btnRefresh;
        private DataGridView dgvBillingOverview;
    }
}
