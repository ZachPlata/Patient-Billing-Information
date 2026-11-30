namespace Patient_Info_and_Billing_System.Admin
{
    partial class uc_AssignRoom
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
            dgvAppointments = new DataGridView();
            lblSelected = new Label();
            lblRoom = new Label();
            cboRoom = new ComboBox();
            btnSelectRoom = new Button();
            btnAssign = new Button();
            btnRefresh = new Button();
            panelHeader = new Panel();
            lblBreadcrumb1 = new Label();
            lblBreadcrumb2 = new Label();
            lblActiveBadge = new Label();
            lblTitleIcon = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(24, 80);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(1543, 591);
            dgvAppointments.TabIndex = 2;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblSelected.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelected.Location = new Point(24, 688);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(113, 20);
            lblSelected.TabIndex = 3;
            lblSelected.Text = "Selected: None";
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblRoom.Location = new Point(24, 728);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(55, 20);
            lblRoom.TabIndex = 4;
            lblRoom.Text = "Room:";
            // 
            // cboRoom
            // 
            cboRoom.DisplayMember = "room_display";
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(84, 724);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(300, 28);
            cboRoom.TabIndex = 5;
            cboRoom.ValueMember = "room_id";
            // 
            // btnSelectRoom
            // 
            btnSelectRoom.BackColor = Color.FromArgb(14, 116, 144);
            btnSelectRoom.FlatAppearance.BorderSize = 0;
            btnSelectRoom.FlatStyle = FlatStyle.Flat;
            btnSelectRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnSelectRoom.ForeColor = Color.White;
            btnSelectRoom.Location = new Point(400, 722);
            btnSelectRoom.Name = "btnSelectRoom";
            btnSelectRoom.Size = new Size(150, 30);
            btnSelectRoom.TabIndex = 6;
            btnSelectRoom.Text = "Open Room Map...";
            btnSelectRoom.UseVisualStyleBackColor = false;
            btnSelectRoom.Click += btnSelectRoom_Click;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.FromArgb(37, 99, 235);
            btnAssign.FlatAppearance.BorderSize = 0;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(564, 722);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(140, 30);
            btnAssign.TabIndex = 7;
            btnAssign.Text = "Assign Room";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(100, 116, 139);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1421, 21);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(248, 250, 252);
            panelHeader.Controls.Add(lblBreadcrumb1);
            panelHeader.Controls.Add(lblBreadcrumb2);
            panelHeader.Controls.Add(lblActiveBadge);
            panelHeader.Controls.Add(lblTitleIcon);
            panelHeader.Controls.Add(label1);
            panelHeader.Controls.Add(btnRefresh);
            panelHeader.Location = new Point(21, 3);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1543, 62);
            panelHeader.TabIndex = 15;
            // 
            // lblBreadcrumb1
            // 
            lblBreadcrumb1.AutoSize = true;
            lblBreadcrumb1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBreadcrumb1.ForeColor = Color.FromArgb(100, 116, 139);
            lblBreadcrumb1.Location = new Point(0, 2);
            lblBreadcrumb1.Name = "lblBreadcrumb1";
            lblBreadcrumb1.Size = new Size(163, 15);
            lblBreadcrumb1.TabIndex = 0;
            lblBreadcrumb1.Text = "Administrative Workspaces   ›";
            // 
            // lblBreadcrumb2
            // 
            lblBreadcrumb2.AutoSize = true;
            lblBreadcrumb2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreadcrumb2.ForeColor = Color.FromArgb(37, 99, 235);
            lblBreadcrumb2.Location = new Point(170, 2);
            lblBreadcrumb2.Name = "lblBreadcrumb2";
            lblBreadcrumb2.Size = new Size(132, 15);
            lblBreadcrumb2.TabIndex = 1;
            lblBreadcrumb2.Text = "Room to Appointment";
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(25, 23);
            label1.Name = "label1";
            label1.Size = new Size(350, 28);
            label1.TabIndex = 4;
            label1.Text = "Clinic Assign Room to Appointment";
            // 
            // uc_AssignRoom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelHeader);
            Controls.Add(btnAssign);
            Controls.Add(btnSelectRoom);
            Controls.Add(cboRoom);
            Controls.Add(lblRoom);
            Controls.Add(lblSelected);
            Controls.Add(dgvAppointments);
            Name = "uc_AssignRoom";
            Size = new Size(1585, 860);
            Load += uc_AssignRoom_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Button btnRefresh;
        private DataGridView dgvAppointments;
        private Label lblSelected;
        private Label lblRoom;
        private ComboBox cboRoom;
        private Button btnSelectRoom;
        private Button btnAssign;
        private Panel panelHeader;
        private Label lblBreadcrumb1;
        private Label lblBreadcrumb2;
        private Label lblActiveBadge;
        private Label lblTitleIcon;
        private Label label1;
    }
}
