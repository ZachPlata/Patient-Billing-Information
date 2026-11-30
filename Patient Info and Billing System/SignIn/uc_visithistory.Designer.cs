namespace Patient_Info_and_Billing_System
{
    partial class uc_visithistory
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
            panel2 = new Panel();
            button5 = new Button();
            label22 = new Label();
            balanceTxtbox = new MaskedTextBox();
            label21 = new Label();
            totalpaidTxtbox = new TextBox();
            totalbillTxtbox = new TextBox();
            label20 = new Label();
            label19 = new Label();
            visithistoryDataGridView = new DataGridView();
            DateColumn = new DataGridViewTextBoxColumn();
            DoctorColumn = new DataGridViewTextBoxColumn();
            DiagnosisColumn = new DataGridViewTextBoxColumn();
            FollowUpColumn = new DataGridViewTextBoxColumn();
            label18 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)visithistoryDataGridView).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(button5);
            panel2.Controls.Add(label22);
            panel2.Controls.Add(balanceTxtbox);
            panel2.Controls.Add(label21);
            panel2.Controls.Add(totalpaidTxtbox);
            panel2.Controls.Add(totalbillTxtbox);
            panel2.Controls.Add(label20);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(visithistoryDataGridView);
            panel2.Controls.Add(label18);
            panel2.Location = new Point(8, 8);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(617, 842);
            panel2.TabIndex = 6;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(37, 99, 235);
            button5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.White;
            button5.Location = new Point(16, 785);
            button5.Margin = new Padding(3, 2, 3, 2);
            button5.Name = "button5";
            button5.Size = new Size(149, 42);
            button5.TabIndex = 9;
            button5.Text = "New Checkup";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(16, 663);
            label22.Name = "label22";
            label22.Size = new Size(66, 21);
            label22.TabIndex = 8;
            label22.Text = "Balance";
            // 
            // balanceTxtbox
            // 
            balanceTxtbox.Font = new Font("Microsoft Sans Serif", 21.75F);
            balanceTxtbox.Location = new Point(16, 686);
            balanceTxtbox.Margin = new Padding(3, 2, 3, 2);
            balanceTxtbox.Name = "balanceTxtbox";
            balanceTxtbox.ReadOnly = true;
            balanceTxtbox.Size = new Size(220, 40);
            balanceTxtbox.TabIndex = 7;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.Location = new Point(297, 570);
            label21.Name = "label21";
            label21.Size = new Size(81, 21);
            label21.TabIndex = 6;
            label21.Text = "Total paid";
            // 
            // totalpaidTxtbox
            // 
            totalpaidTxtbox.Font = new Font("Microsoft Sans Serif", 21.75F);
            totalpaidTxtbox.Location = new Point(297, 602);
            totalpaidTxtbox.Margin = new Padding(3, 2, 3, 2);
            totalpaidTxtbox.Name = "totalpaidTxtbox";
            totalpaidTxtbox.ReadOnly = true;
            totalpaidTxtbox.Size = new Size(226, 40);
            totalpaidTxtbox.TabIndex = 5;
            // 
            // totalbillTxtbox
            // 
            totalbillTxtbox.Font = new Font("Microsoft Sans Serif", 21.75F);
            totalbillTxtbox.Location = new Point(16, 602);
            totalbillTxtbox.Margin = new Padding(3, 2, 3, 2);
            totalbillTxtbox.Name = "totalbillTxtbox";
            totalbillTxtbox.ReadOnly = true;
            totalbillTxtbox.Size = new Size(220, 40);
            totalbillTxtbox.TabIndex = 4;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(16, 570);
            label20.Name = "label20";
            label20.Size = new Size(90, 21);
            label20.TabIndex = 3;
            label20.Text = "Total billed";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.FromArgb(17, 34, 64);
            label19.Location = new Point(6, 515);
            label19.Name = "label19";
            label19.Size = new Size(159, 25);
            label19.TabIndex = 2;
            label19.Text = "Billing Summary";
            // 
            // visithistoryDataGridView
            // 
            visithistoryDataGridView.AllowUserToAddRows = false;
            visithistoryDataGridView.AllowUserToDeleteRows = false;
            visithistoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            visithistoryDataGridView.Columns.AddRange(new DataGridViewColumn[] { DateColumn, DoctorColumn, DiagnosisColumn, FollowUpColumn });
            visithistoryDataGridView.Location = new Point(16, 34);
            visithistoryDataGridView.Margin = new Padding(3, 2, 3, 2);
            visithistoryDataGridView.Name = "visithistoryDataGridView";
            visithistoryDataGridView.ReadOnly = true;
            visithistoryDataGridView.RowHeadersWidth = 51;
            visithistoryDataGridView.Size = new Size(581, 468);
            visithistoryDataGridView.TabIndex = 1;
            // 
            // DateColumn
            // 
            DateColumn.HeaderText = "Date";
            DateColumn.MinimumWidth = 6;
            DateColumn.Name = "DateColumn";
            DateColumn.ReadOnly = true;
            // 
            // DoctorColumn
            // 
            DoctorColumn.HeaderText = "Doctor";
            DoctorColumn.MinimumWidth = 6;
            DoctorColumn.Name = "DoctorColumn";
            DoctorColumn.ReadOnly = true;
            DoctorColumn.Width = 125;
            // 
            // DiagnosisColumn
            // 
            DiagnosisColumn.HeaderText = "Diagnosis";
            DiagnosisColumn.MinimumWidth = 6;
            DiagnosisColumn.Name = "DiagnosisColumn";
            DiagnosisColumn.ReadOnly = true;
            DiagnosisColumn.Width = 150;
            // 
            // FollowUpColumn
            // 
            FollowUpColumn.HeaderText = "Follow-up";
            FollowUpColumn.MinimumWidth = 6;
            FollowUpColumn.Name = "FollowUpColumn";
            FollowUpColumn.ReadOnly = true;
            FollowUpColumn.Width = 160;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.FromArgb(17, 34, 64);
            label18.Location = new Point(6, 4);
            label18.Name = "label18";
            label18.Size = new Size(121, 25);
            label18.TabIndex = 0;
            label18.Text = "Visit History";
            // 
            // uc_visithistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 858);
            Controls.Add(panel2);
            Name = "uc_visithistory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Visit History";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)visithistoryDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button button5;
        private Label label22;
        private MaskedTextBox balanceTxtbox;
        private Label label21;
        private TextBox totalpaidTxtbox;
        private TextBox totalbillTxtbox;
        private Label label20;
        private Label label19;
        private DataGridView visithistoryDataGridView;
        private DataGridViewTextBoxColumn DateColumn;
        private DataGridViewTextBoxColumn DoctorColumn;
        private DataGridViewTextBoxColumn DiagnosisColumn;
        private DataGridViewTextBoxColumn FollowUpColumn;
        private Label label18;
    }
}
