using System;
using System.Windows.Forms;
using System.Drawing;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 🔥 FORCE MODERN FLAT BUTTON
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.UseVisualStyleBackColor = false;

            btnLogin.BackColor = Color.FromArgb(0, 60, 0); // dark green
            btnLogin.ForeColor = Color.LightGreen;

            btnLogin.FlatAppearance.BorderSize = 0;

            // ❌ IMPORTANT: alisin system hover control
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 60, 0);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 80, 0);

            // 🔥 CONNECT EVENTS (IMPORTANT)
            btnLogin.MouseEnter += btnLogin_MouseEnter;
            btnLogin.MouseLeave += btnLogin_MouseLeave;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            // 🔥 ADMIN LOGIN
            if (username == "admin" && password == "admin1234")
            {
                UserSession.Username = "admin";
                UserSession.Role = "Admin";

                MessageBox.Show("Welcome Admin!");

                new Dashboard().Show();
                this.Hide();
                return;
            }

            // 🔥 CASHIER LOGIN
            if (username == "cashier" && password == "cashier1234")
            {
                UserSession.Username = "cashier";
                UserSession.Role = "Cashier";

                MessageBox.Show("Welcome Cashier!");

                new Cashier().Show();
                this.Hide();
                return;
            }

            // ❌ INVALID LOGIN
            MessageBox.Show("Invalid username or password!");
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // 🔥 GREEN HOVER EFFECT
        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(0, 140, 0); // bright green hover
            btnLogin.ForeColor = Color.White;

            btnLogin.FlatAppearance.BorderSize = 2;
            btnLogin.FlatAppearance.BorderColor = Color.Lime;
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(0, 60, 0); // back dark green
            btnLogin.ForeColor = Color.LightGreen;

            btnLogin.FlatAppearance.BorderSize = 0;
        }
    }
}