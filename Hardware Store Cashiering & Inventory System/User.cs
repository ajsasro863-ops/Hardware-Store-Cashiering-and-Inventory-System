using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class User : Form
    {
        // 🔥 LOCAL USER LIST
        private List<UserModel> users = new List<UserModel>();
        private int userCounter = 1;

        public User()
        {
            InitializeComponent();
            this.Load += User_Load;
        }

        // 🔥 USER MODEL
        public class UserModel
        {
            public int ID { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
            public string Status { get; set; }
            public DateTime DateCreated { get; set; }
        }

        private void User_Load(object sender, EventArgs e)
        {
            dgvUserlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUserlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUserlist.MultiSelect = false;

            cbxRole.Items.Clear();
            cbxRole.Items.Add("Admin");
            cbxRole.Items.Add("Cashier");

            cbxStatus.Items.Clear();
            cbxStatus.Items.Add("Active");
            cbxStatus.Items.Add("Inactive");

            LoadData();
        }

        private void LoadData()
        {
            dgvUserlist.Rows.Clear();

            foreach (var u in users)
            {
                int rowIndex = dgvUserlist.Rows.Add(
                    u.ID,
                    u.Username,
                    u.Role,
                    u.Status,
                    u.DateCreated.ToString("MMM dd, yyyy")
                );

                // 🔥 COLOR STATUS
                if (u.Status == "Active")
                {
                    dgvUserlist.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightGreen;
                    dgvUserlist.Rows[rowIndex].Cells[3].Style.ForeColor = Color.Black;
                }
                else if (u.Status == "Inactive")
                {
                    dgvUserlist.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightCoral;
                    dgvUserlist.Rows[rowIndex].Cells[3].Style.ForeColor = Color.White;
                }
            }
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cbxRole.SelectedIndex = -1;
            cbxStatus.SelectedIndex = -1;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" ||
                txtPassword.Text == "" ||
                txtConfirmPassword.Text == "" ||
                cbxRole.Text == "" ||
                cbxStatus.Text == "")
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password not match!");
                return;
            }

            users.Add(new UserModel
            {
                ID = userCounter++,
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Role = cbxRole.Text,
                Status = cbxStatus.Text,
                DateCreated = DateTime.Now
            });

            LoadData();
            ClearFields();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUserlist.CurrentRow == null) return;

            int index = dgvUserlist.CurrentRow.Index;

            if (index >= 0 && index < users.Count)
            {
                users.RemoveAt(index);
                LoadData();
            }
        }

        private void dgvUserlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUserlist.Rows[e.RowIndex];

                txtUsername.Text = row.Cells[1].Value?.ToString();
                cbxRole.Text = row.Cells[2].Value?.ToString();
                cbxStatus.Text = row.Cells[3].Value?.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            string role = UserSession.Role?.Trim();

            if (role == "Cashier")
            {
                Application.Exit();
            }
            else if (role == "Admin")
            {
                new Dashboard().Show();
                this.Close();
            }
        }
    }
}