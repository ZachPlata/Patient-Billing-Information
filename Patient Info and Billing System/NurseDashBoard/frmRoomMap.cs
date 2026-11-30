using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NurseDashBoard
{
    public partial class frmRoomMap : Form
    {
        public int selectedRoomID = 0;
        public string selectedRoomName = "";

        private bool mapReady = false;

        public frmRoomMap()
        {
            InitializeComponent();
        }

        private void frmRoomMap_Load(object sender, EventArgs e)
        {
            mapReady = true;
            LoadMap();
        }

        // wired in the Designer to dtpDate.ValueChanged and dtpTime.ValueChanged
        private void MapFilter_Changed(object sender, EventArgs e)
        {
            if (mapReady == false)
            {
                return;
            }

            LoadMap();
        }

        private void LoadMap()
        {
            try
            {
                string slotDate = dtpDate.Value.ToString("yyyy-MM-dd");
                string slotTime = dtpTime.Value.ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture);

                MySqlConnection conn = new MySqlConnection("server=localhost;user id=root;database=metro_care_db;password=;");
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT r.room_id, r.room_name, r.room_type, r.status AS room_status, " +
                    "r.doctor_id, d.full_name AS doctor_name, " +
                    "(SELECT COUNT(*) FROM Appointments a WHERE a.room_id = r.room_id " +
                    "AND a.scheduled_date = '" + slotDate + "' " +
                    "AND a.scheduled_time = '" + slotTime + "' " +
                    "AND a.status IN ('Scheduled', 'In Consultation')) AS busy " +
                    "FROM rooms r LEFT JOIN Users d ON r.doctor_id = d.user_id " +
                    "ORDER BY r.room_name", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // dispose the old cards before drawing the new ones
                while (flpRooms.Controls.Count > 0)
                {
                    flpRooms.Controls[0].Dispose();
                }

                int availableCount = 0;

                foreach (DataRow objRow in dt.Rows)
                {
                    string state = GetRoomState(objRow);
                    Panel objCard = CreateRoomCard(objRow, state);
                    flpRooms.Controls.Add(objCard);

                    if (state == "Available")
                    {
                        availableCount++;
                    }
                }

                lblSummary.Text = "Available Rooms: " + availableCount + " of " + dt.Rows.Count +
                    " (Slot: " + slotDate + " " + slotTime + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string GetRoomState(DataRow objRow)
        {
            // rooms.status is 'Available' or 'Maintenance'; a room also needs a doctor to be bookable
            if (objRow["room_status"].ToString() != "Available" || objRow["doctor_id"] == DBNull.Value)
            {
                return "Unavailable";
            }

            if (Convert.ToInt32(objRow["busy"]) > 0)
            {
                return "Occupied";
            }

            return "Available";
        }

        private Panel CreateRoomCard(DataRow objRow, string state)
        {
            Color backColor = Color.FromArgb(209, 250, 229);
            Color tagColor = Color.FromArgb(5, 150, 105);
            string tagText = "AVAILABLE";
            string hintText = "\u2713 Click room to select";

            if (state == "Occupied")
            {
                backColor = Color.FromArgb(254, 226, 226);
                tagColor = Color.FromArgb(220, 38, 38);
                tagText = "OCCUPIED";
                hintText = "\u2717 Booked at this time";
            }
            else if (state == "Unavailable")
            {
                backColor = Color.FromArgb(229, 231, 235);
                tagColor = Color.FromArgb(107, 114, 128);
                tagText = "UNAVAILABLE";
                hintText = "No doctor / maintenance";
            }

            Panel objCard = new Panel();
            objCard.Size = new Size(200, 112);
            objCard.Margin = new Padding(6);
            objCard.BackColor = backColor;
            objCard.BorderStyle = BorderStyle.FixedSingle;
            objCard.Tag = objRow;
            if (state == "Available")
            {
                objCard.Cursor = Cursors.Hand;
            }
            objCard.Click += RoomCard_Click;

            Font boldFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Font normalFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Font smallFont = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Font tagFont = new Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

            Color darkText = Color.FromArgb(15, 23, 42);

            string doctorText = "No doctor assigned";
            if (objRow["doctor_id"] != DBNull.Value)
            {
                doctorText = objRow["doctor_name"].ToString();
            }

            CreateCardLabel(objCard, objRow["room_type"].ToString(), 8, 6, 96, boldFont, darkText);
            Label objTag = CreateCardLabel(objCard, tagText, 108, 6, 84, tagFont, Color.White);
            objTag.BackColor = tagColor;
            objTag.TextAlign = ContentAlignment.MiddleCenter;

            CreateCardLabel(objCard, objRow["room_name"].ToString(), 8, 32, 184, normalFont, darkText);
            CreateCardLabel(objCard, doctorText, 8, 54, 184, smallFont, darkText);
            CreateCardLabel(objCard, hintText, 8, 86, 184, smallFont, tagColor);

            return objCard;
        }

        private Label CreateCardLabel(Panel objCard, string text, int x, int y, int width, Font objFont, Color textColor)
        {
            Label objLabel = new Label();
            objLabel.AutoSize = false;
            objLabel.AutoEllipsis = true;
            objLabel.Size = new Size(width, 18);
            objLabel.Location = new Point(x, y);
            objLabel.Text = text;
            objLabel.Font = objFont;
            objLabel.ForeColor = textColor;
            objLabel.BackColor = Color.Transparent;
            objLabel.Cursor = objCard.Cursor;
            objLabel.Click += RoomCard_Click;
            objCard.Controls.Add(objLabel);
            return objLabel;
        }

        private void RoomCard_Click(object sender, EventArgs e)
        {
            try
            {
                Control objControl = (Control)sender;
                Panel objCard = objControl as Panel;

                if (objCard == null)
                {
                    objCard = (Panel)objControl.Parent;
                }

                DataRow objRow = (DataRow)objCard.Tag;
                string state = GetRoomState(objRow);

                if (state == "Occupied")
                {
                    MessageBox.Show("This room is already booked at the selected date and time.", "Room Occupied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (state == "Unavailable")
                {
                    MessageBox.Show("This room has no assigned doctor or is under maintenance.", "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer;
                answer = MessageBox.Show("Select " + objRow["room_name"].ToString() + " for " +
                    dtpDate.Value.ToString("yyyy-MM-dd") + " " + dtpTime.Value.ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture) + "?",
                    "Select Room", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.No)
                {
                    return;
                }

                selectedRoomID = Convert.ToInt32(objRow["room_id"]);
                selectedRoomName = objRow["room_name"].ToString();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMap();
        }
    }
}
