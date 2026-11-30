namespace NurseDashBoard
{
    partial class frmRoomMap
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
            pnlTop = new Panel();
            lblLegendUnavail = new Label();
            pnlLegendUnavail = new Panel();
            lblLegendOccupied = new Label();
            pnlLegendOccupied = new Panel();
            lblLegendAvail = new Label();
            pnlLegendAvail = new Panel();
            btnRefresh = new Button();
            dtpTime = new DateTimePicker();
            lblTime = new Label();
            dtpDate = new DateTimePicker();
            lblDate = new Label();
            flpRooms = new FlowLayoutPanel();
            pnlBottom = new Panel();
            btnClose = new Button();
            lblSummary = new Label();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(248, 250, 252);
            pnlTop.Controls.Add(lblLegendUnavail);
            pnlTop.Controls.Add(pnlLegendUnavail);
            pnlTop.Controls.Add(lblLegendOccupied);
            pnlTop.Controls.Add(pnlLegendOccupied);
            pnlTop.Controls.Add(lblLegendAvail);
            pnlTop.Controls.Add(pnlLegendAvail);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(dtpTime);
            pnlTop.Controls.Add(lblTime);
            pnlTop.Controls.Add(dtpDate);
            pnlTop.Controls.Add(lblDate);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(704, 88);
            pnlTop.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(16, 16);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 17);
            lblDate.TabIndex = 0;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(64, 12);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 25);
            dtpDate.TabIndex = 1;
            dtpDate.ValueChanged += MapFilter_Changed;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(220, 16);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(43, 17);
            lblTime.TabIndex = 2;
            lblTime.Text = "Time:";
            // 
            // dtpTime
            // 
            dtpTime.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.Location = new Point(270, 12);
            dtpTime.Name = "dtpTime";
            dtpTime.ShowUpDown = true;
            dtpTime.Size = new Size(130, 25);
            dtpTime.TabIndex = 3;
            dtpTime.ValueChanged += MapFilter_Changed;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(564, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(124, 30);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh Map";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlLegendAvail
            // 
            pnlLegendAvail.BackColor = Color.FromArgb(5, 150, 105);
            pnlLegendAvail.Location = new Point(16, 54);
            pnlLegendAvail.Name = "pnlLegendAvail";
            pnlLegendAvail.Size = new Size(16, 16);
            pnlLegendAvail.TabIndex = 5;
            // 
            // lblLegendAvail
            // 
            lblLegendAvail.AutoSize = true;
            lblLegendAvail.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendAvail.Location = new Point(38, 54);
            lblLegendAvail.Name = "lblLegendAvail";
            lblLegendAvail.Size = new Size(57, 15);
            lblLegendAvail.TabIndex = 6;
            lblLegendAvail.Text = "Available";
            // 
            // pnlLegendOccupied
            // 
            pnlLegendOccupied.BackColor = Color.FromArgb(220, 38, 38);
            pnlLegendOccupied.Location = new Point(120, 54);
            pnlLegendOccupied.Name = "pnlLegendOccupied";
            pnlLegendOccupied.Size = new Size(16, 16);
            pnlLegendOccupied.TabIndex = 7;
            // 
            // lblLegendOccupied
            // 
            lblLegendOccupied.AutoSize = true;
            lblLegendOccupied.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendOccupied.Location = new Point(142, 54);
            lblLegendOccupied.Name = "lblLegendOccupied";
            lblLegendOccupied.Size = new Size(58, 15);
            lblLegendOccupied.TabIndex = 8;
            lblLegendOccupied.Text = "Occupied";
            // 
            // pnlLegendUnavail
            // 
            pnlLegendUnavail.BackColor = Color.FromArgb(107, 114, 128);
            pnlLegendUnavail.Location = new Point(226, 54);
            pnlLegendUnavail.Name = "pnlLegendUnavail";
            pnlLegendUnavail.Size = new Size(16, 16);
            pnlLegendUnavail.TabIndex = 9;
            // 
            // lblLegendUnavail
            // 
            lblLegendUnavail.AutoSize = true;
            lblLegendUnavail.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendUnavail.Location = new Point(248, 54);
            lblLegendUnavail.Name = "lblLegendUnavail";
            lblLegendUnavail.Size = new Size(71, 15);
            lblLegendUnavail.TabIndex = 10;
            lblLegendUnavail.Text = "Unavailable";
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.BackColor = Color.White;
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.Location = new Point(0, 88);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(10);
            flpRooms.Size = new Size(704, 322);
            flpRooms.TabIndex = 1;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(248, 250, 252);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Controls.Add(lblSummary);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 410);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(704, 52);
            pnlBottom.TabIndex = 2;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummary.Location = new Point(16, 17);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(160, 17);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Available Rooms: 0 of 0";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(100, 116, 139);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(588, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 30);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // frmRoomMap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(704, 462);
            Controls.Add(flpRooms);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmRoomMap";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Room Availability Map";
            Load += frmRoomMap_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblDate;
        public DateTimePicker dtpDate;
        private Label lblTime;
        public DateTimePicker dtpTime;
        private Button btnRefresh;
        private Panel pnlLegendAvail;
        private Label lblLegendAvail;
        private Panel pnlLegendOccupied;
        private Label lblLegendOccupied;
        private Panel pnlLegendUnavail;
        private Label lblLegendUnavail;
        private FlowLayoutPanel flpRooms;
        private Panel pnlBottom;
        private Label lblSummary;
        private Button btnClose;
    }
}
