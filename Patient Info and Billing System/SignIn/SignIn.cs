using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using NurseDashBoard;
using Org.BouncyCastle.Asn1.Mozilla;
using Patient_Info_and_Billing_System.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Patient_Info_and_Billing_System.Doctor;
using Patient_Info_and_Billing_System.BillingStaff;
namespace Patient_Info_and_Billing_System.LogIn
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }
        private string selectedRole = "";

        private void SignIn_Load(object sender, EventArgs e)
        {
            txtUser.Text = "";
            txtUser.PlaceholderText = "Enter Username";
            txtPassword.PlaceholderText = "Enter Password";
            this.ActiveControl = button1;
            selectedRole = "";

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedRole == "")
            {
                MessageBox.Show("Please select a role before signing in", "No Role Selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string connstring = "server=localhost; database=metro_care_db; uid=root";
            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd = new MySqlCommand();
            MySqlDataReader dr;


            try
            {
                conn.Open();
                cmd.CommandText = "SELECT user_id, username, password_hash, role, full_name, COALESCE(specialty, role) AS specialty " +
                          "FROM users " +
                          "WHERE username = '" + txtUser.Text + "' " +
                          "AND password_hash = '" + txtPassword.Text + "'";
                cmd.Connection = conn;
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtHideUser.Text = dr["username"].ToString();
                    txtHidePw.Text = dr["password_hash"].ToString();
                    txtHideType.Text = dr["role"].ToString();
                    string role = dr["role"].ToString();
                    string fullName = dr["full_name"].ToString();
                    string specialty = dr["specialty"].ToString();

                    if (role != selectedRole)
                    {
                        MessageBox.Show("Access Denied. The selected role does not match your account", "Role Mismatch",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    this.Hide();
                    if (role == "Admin")
                    {
                        AdminForm adminForm = new AdminForm();
                        adminForm.userLabel.Text = fullName;
                        adminForm.Show();
                    }
                    else if (role == "Nurse")
                    {
                        Nurse nurseForm = new Nurse();
                        nurseForm.userLabel.Text = fullName;
                        nurseForm.specializ_label.Text = specialty;
                        nurseForm.Show();
                    }
                    else if (role == "Doctor")
                    {
                        DoctorForm doctorForm = new DoctorForm();
                        doctorForm.currentDoctorID = dr["user_id"].ToString();
                        doctorForm.currentDoctorName = fullName;
                        doctorForm.userLabel.Text = fullName;
                        doctorForm.specializ_label.Text = specialty;
                        doctorForm.Show();
                    }
                    else if (role == "Billing")
                    {
                        BillingStaffForm billingForm = new BillingStaffForm();
                        billingForm.userLabel.Text = fullName;
                        billingForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("User has an invalid role assigned.");
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }

        private void SelectedButton(Button selected)
        {
            foreach (Button btn in new[] { button3, button4, button5, button6 })
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(17, 34, 64);
            }
            selected.BackColor = Color.FromArgb(17, 34, 64);
            selected.ForeColor = Color.White;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            selectedRole = "Admin";
            SelectedButton(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            selectedRole = "Doctor";
            SelectedButton(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            selectedRole = "Nurse";
            SelectedButton(button5);
        }
        private void ClearRoleColorButtons()
        {
            Button[] roleButtons =
            {
                button3, button4, button5, button6
            };
            foreach (Button btn in roleButtons)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(17, 34, 64);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPassword.Clear();
            selectedRole = "";
            ClearRoleColorButtons();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            selectedRole = "Billing";
            SelectedButton(button6);
        }
    }
}
