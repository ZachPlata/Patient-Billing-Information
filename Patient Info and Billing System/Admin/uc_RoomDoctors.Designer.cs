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
            lblTitle = new Label();
            lblSelectedRoom = new Label();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            btnAssignDoctor = new Button();
            btnRemoveDoctor = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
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
            lblTitle.Size = new Size(218, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Room Doctor Assignment";
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(24, 60);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(760, 320);
            dgvRooms.TabIndex = 1;
            dgvRooms.CellClick += dgvRooms_CellClick;
            // 
            // lblSelectedRoom
            // 
            lblSelectedRoom.AutoSize = true;
            lblSelectedRoom.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedRoom.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelectedRoom.Location = new Point(24, 400);
            lblSelectedRoom.Name = "lblSelectedRoom";
            lblSelectedRoom.Size = new Size(156, 19);
            lblSelectedRoom.TabIndex = 2;
            lblSelectedRoom.Text = "Selected Room: None";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctor.Location = new Point(24, 438);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(55, 17);
            lblDoctor.TabIndex = 3;
            lblDoctor.Text = "Doctor:";
            // 
            // cboDoctor
            // 
            cboDoctor.DisplayMember = "full_name";
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(92, 434);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(280, 25);
            cboDoctor.TabIndex = 4;
            cboDoctor.ValueMember = "user_id";
            // 
            // btnAssignDoctor
            // 
            btnAssignDoctor.BackColor = Color.FromArgb(37, 99, 235);
            btnAssignDoctor.FlatAppearance.BorderSize = 0;
            btnAssignDoctor.FlatStyle = FlatStyle.Flat;
            btnAssignDoctor.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssignDoctor.ForeColor = Color.White;
            btnAssignDoctor.Location = new Point(392, 432);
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
            btnRemoveDoctor.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemoveDoctor.ForeColor = Color.White;
            btnRemoveDoctor.Location = new Point(544, 432);
            btnRemoveDoctor.Name = "btnRemoveDoctor";
            btnRemoveDoctor.Size = new Size(140, 30);
            btnRemoveDoctor.TabIndex = 6;
            btnRemoveDoctor.Text = "Remove Doctor";
            btnRemoveDoctor.UseVisualStyleBackColor = false;
            btnRemoveDoctor.Click += btnRemoveDoctor_Click;
            // 
            // uc_RoomDoctors
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(btnRemoveDoctor);
            Controls.Add(btnAssignDoctor);
            Controls.Add(cboDoctor);
            Controls.Add(lblDoctor);
            Controls.Add(lblSelectedRoom);
            Controls.Add(dgvRooms);
            Controls.Add(lblTitle);
            Name = "uc_RoomDoctors";
            Size = new Size(820, 500);
            Load += uc_RoomDoctors_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label lblTitle;
        private DataGridView dgvRooms;
        private Label lblSelectedRoom;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private Button btnAssignDoctor;
        private Button btnRemoveDoctor;
    }
}
