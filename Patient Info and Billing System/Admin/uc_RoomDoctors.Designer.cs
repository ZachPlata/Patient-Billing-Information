namespace Patient_Info_and_Billing_System.Admin
{
    partial class uc_RoomDoctors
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
            dgvRooms = new DataGridView();
            lblSelectedRoom = new Label();
            lblRoomName = new Label();
            txtRoomName = new TextBox();
            lblRoomType = new Label();
            cboRoomType = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnAddRoom = new Button();
            btnUpdateRoom = new Button();
            btnDeleteRoom = new Button();
            btnClearRoom = new Button();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            btnAssignDoctor = new Button();
            btnRemoveDoctor = new Button();
            panelHeader = new Panel();
            lblBreadcrumb1 = new Label();
            lblBreadcrumb2 = new Label();
            lblActiveBadge = new Label();
            lblTitleIcon = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(24, 81);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(1529, 540);
            dgvRooms.TabIndex = 1;
            dgvRooms.CellClick += dgvRooms_CellClick;
            // 
            // lblSelectedRoom
            // 
            lblSelectedRoom.AutoSize = true;
            lblSelectedRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblSelectedRoom.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelectedRoom.Location = new Point(28, 642);
            lblSelectedRoom.Name = "lblSelectedRoom";
            lblSelectedRoom.Size = new Size(159, 20);
            lblSelectedRoom.TabIndex = 2;
            lblSelectedRoom.Text = "Selected Room: None";
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblRoomName.Location = new Point(27, 683);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(96, 20);
            lblRoomName.TabIndex = 7;
            lblRoomName.Text = "Room Name:";
            // 
            // txtRoomName
            // 
            txtRoomName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular);
            txtRoomName.Location = new Point(129, 680);
            txtRoomName.Name = "txtRoomName";
            txtRoomName.Size = new Size(200, 27);
            txtRoomName.TabIndex = 8;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblRoomType.Location = new Point(347, 683);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(46, 20);
            lblRoomType.TabIndex = 9;
            lblRoomType.Text = "Type:";
            // 
            // cboRoomType
            // 
            cboRoomType.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular);
            cboRoomType.FormattingEnabled = true;
            cboRoomType.Location = new Point(399, 680);
            cboRoomType.Name = "cboRoomType";
            cboRoomType.Size = new Size(180, 28);
            cboRoomType.TabIndex = 10;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblStatus.Location = new Point(597, 683);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 20);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(660, 680);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(160, 28);
            cboStatus.TabIndex = 12;
            // 
            // btnAddRoom
            // 
            btnAddRoom.BackColor = Color.FromArgb(37, 99, 235);
            btnAddRoom.FlatAppearance.BorderSize = 0;
            btnAddRoom.FlatStyle = FlatStyle.Flat;
            btnAddRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Location = new Point(840, 680);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(120, 30);
            btnAddRoom.TabIndex = 13;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = false;
            btnAddRoom.Click += btnAddRoom_Click;
            // 
            // btnUpdateRoom
            // 
            btnUpdateRoom.BackColor = Color.FromArgb(16, 185, 129);
            btnUpdateRoom.FlatAppearance.BorderSize = 0;
            btnUpdateRoom.FlatStyle = FlatStyle.Flat;
            btnUpdateRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnUpdateRoom.ForeColor = Color.White;
            btnUpdateRoom.Location = new Point(974, 680);
            btnUpdateRoom.Name = "btnUpdateRoom";
            btnUpdateRoom.Size = new Size(130, 30);
            btnUpdateRoom.TabIndex = 15;
            btnUpdateRoom.Text = "Update Room";
            btnUpdateRoom.UseVisualStyleBackColor = false;
            btnUpdateRoom.Click += btnUpdateRoom_Click;
            // 
            // btnDeleteRoom
            // 
            btnDeleteRoom.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteRoom.FlatAppearance.BorderSize = 0;
            btnDeleteRoom.FlatStyle = FlatStyle.Flat;
            btnDeleteRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnDeleteRoom.ForeColor = Color.White;
            btnDeleteRoom.Location = new Point(1118, 680);
            btnDeleteRoom.Name = "btnDeleteRoom";
            btnDeleteRoom.Size = new Size(130, 30);
            btnDeleteRoom.TabIndex = 16;
            btnDeleteRoom.Text = "Delete Room";
            btnDeleteRoom.UseVisualStyleBackColor = false;
            btnDeleteRoom.Click += btnDeleteRoom_Click;
            // 
            // btnClearRoom
            // 
            btnClearRoom.BackColor = Color.FromArgb(100, 116, 139);
            btnClearRoom.FlatAppearance.BorderSize = 0;
            btnClearRoom.FlatStyle = FlatStyle.Flat;
            btnClearRoom.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnClearRoom.ForeColor = Color.White;
            btnClearRoom.Location = new Point(1262, 680);
            btnClearRoom.Name = "btnClearRoom";
            btnClearRoom.Size = new Size(100, 30);
            btnClearRoom.TabIndex = 17;
            btnClearRoom.Text = "Clear";
            btnClearRoom.UseVisualStyleBackColor = false;
            btnClearRoom.Click += btnClearRoom_Click;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblDoctor.Location = new Point(27, 733);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(62, 20);
            lblDoctor.TabIndex = 3;
            lblDoctor.Text = "Doctor:";
            // 
            // cboDoctor
            // 
            cboDoctor.DisplayMember = "full_name";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(129, 730);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(280, 28);
            cboDoctor.TabIndex = 4;
            cboDoctor.ValueMember = "user_id";
            // 
            // btnAssignDoctor
            // 
            btnAssignDoctor.BackColor = Color.FromArgb(37, 99, 235);
            btnAssignDoctor.FlatAppearance.BorderSize = 0;
            btnAssignDoctor.FlatStyle = FlatStyle.Flat;
            btnAssignDoctor.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnAssignDoctor.ForeColor = Color.White;
            btnAssignDoctor.Location = new Point(427, 730);
            btnAssignDoctor.Name = "btnAssignDoctor";
            btnAssignDoctor.Size = new Size(140, 30);
            btnAssignDoctor.TabIndex = 5;
            btnAssignDoctor.Text = "Assign Doctor";
            btnAssignDoctor.UseVisualStyleBackColor = false;
            btnAssignDoctor.Click += btnAssignDoctor_Click;
            // 
            // btnRemoveDoctor
            // 
            btnRemoveDoctor.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveDoctor.FlatAppearance.BorderSize = 0;
            btnRemoveDoctor.FlatStyle = FlatStyle.Flat;
            btnRemoveDoctor.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnRemoveDoctor.ForeColor = Color.White;
            btnRemoveDoctor.Location = new Point(585, 730);
            btnRemoveDoctor.Name = "btnRemoveDoctor";
            btnRemoveDoctor.Size = new Size(140, 30);
            btnRemoveDoctor.TabIndex = 6;
            btnRemoveDoctor.Text = "Remove Doctor";
            btnRemoveDoctor.UseVisualStyleBackColor = false;
            btnRemoveDoctor.Click += btnRemoveDoctor_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(248, 250, 252);
            panelHeader.Controls.Add(lblBreadcrumb1);
            panelHeader.Controls.Add(lblBreadcrumb2);
            panelHeader.Controls.Add(lblActiveBadge);
            panelHeader.Controls.Add(lblTitleIcon);
            panelHeader.Controls.Add(label1);
            panelHeader.Location = new Point(21, 3);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1543, 62);
            panelHeader.TabIndex = 14;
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
            lblBreadcrumb2.Size = new Size(150, 15);
            lblBreadcrumb2.TabIndex = 1;
            lblBreadcrumb2.Text = "Room Doctor Assignment";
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
            label1.Size = new Size(313, 28);
            label1.TabIndex = 4;
            label1.Text = "Clinic Room Doctor Assignment";
            label1.Click += label1_Click;
            // 
            // uc_RoomDoctors
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(panelHeader);
            Controls.Add(btnClearRoom);
            Controls.Add(btnDeleteRoom);
            Controls.Add(btnUpdateRoom);
            Controls.Add(btnAddRoom);
            Controls.Add(cboStatus);
            Controls.Add(lblStatus);
            Controls.Add(cboRoomType);
            Controls.Add(lblRoomType);
            Controls.Add(txtRoomName);
            Controls.Add(lblRoomName);
            Controls.Add(btnRemoveDoctor);
            Controls.Add(btnAssignDoctor);
            Controls.Add(cboDoctor);
            Controls.Add(lblDoctor);
            Controls.Add(lblSelectedRoom);
            Controls.Add(dgvRooms);
            Name = "uc_RoomDoctors";
            Size = new Size(1585, 860);
            Load += uc_RoomDoctors_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private DataGridView dgvRooms;
        private Label lblSelectedRoom;
        private Label lblRoomName;
        private TextBox txtRoomName;
        private Label lblRoomType;
        private ComboBox cboRoomType;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnAddRoom;
        private Button btnUpdateRoom;
        private Button btnDeleteRoom;
        private Button btnClearRoom;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private Button btnAssignDoctor;
        private Button btnRemoveDoctor;
        private Panel panelHeader;
        private Label lblBreadcrumb1;
        private Label lblBreadcrumb2;
        private Label lblActiveBadge;
        private Label lblTitleIcon;
        private Label label1;
    }
}
