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
            lblTitle = new Label();
            dgvAppointments = new DataGridView();
            lblSelected = new Label();
            lblRoom = new Label();
            cboRoom = new ComboBox();
            btnSelectRoom = new Button();
            btnAssign = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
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
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(276, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Assign Room to Appointment";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(100, 116, 139);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(784, 18);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(24, 60);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(870, 340);
            dgvAppointments.TabIndex = 2;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelected.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelected.Location = new Point(24, 418);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(115, 19);
            lblSelected.TabIndex = 3;
            lblSelected.Text = "Selected: None";
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoom.Location = new Point(24, 458);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(49, 17);
            lblRoom.TabIndex = 4;
            lblRoom.Text = "Room:";
            // 
            // cboRoom
            // 
            cboRoom.DisplayMember = "room_display";
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(84, 454);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(300, 25);
            cboRoom.TabIndex = 5;
            cboRoom.ValueMember = "room_id";
            // 
            // btnSelectRoom
            // 
            btnSelectRoom.BackColor = Color.FromArgb(14, 116, 144);
            btnSelectRoom.FlatAppearance.BorderSize = 0;
            btnSelectRoom.FlatStyle = FlatStyle.Flat;
            btnSelectRoom.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectRoom.ForeColor = Color.White;
            btnSelectRoom.Location = new Point(400, 452);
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
            btnAssign.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(564, 452);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(140, 30);
            btnAssign.TabIndex = 7;
            btnAssign.Text = "Assign Room";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // uc_AssignRoom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(btnAssign);
            Controls.Add(btnSelectRoom);
            Controls.Add(cboRoom);
            Controls.Add(lblRoom);
            Controls.Add(lblSelected);
            Controls.Add(dgvAppointments);
            Controls.Add(btnRefresh);
            Controls.Add(lblTitle);
            Name = "uc_AssignRoom";
            Size = new Size(920, 520);
            Load += uc_AssignRoom_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label lblTitle;
        private Button btnRefresh;
        private DataGridView dgvAppointments;
        private Label lblSelected;
        private Label lblRoom;
        private ComboBox cboRoom;
        private Button btnSelectRoom;
        private Button btnAssign;
    }
}
