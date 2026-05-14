using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Category : Form
    {
        Database db = new Database();
        int selectedId = 0;

        // 🔥 EVENT PARA AUTO SYNC SA INVENTORY
        public static event Action CategoryUpdated;

        public Category()
        {
            InitializeComponent();
            LoadData();
            LoadToMemory();

           
        }

        // =========================
        // LOAD GRID
        // =========================
        private void LoadData()
        {
            dgvCategory.DataSource = db.GetData("SELECT * FROM Categories");
        }

        // =========================
        // LOAD TO MEMORY
        // =========================
        private void LoadToMemory()
        {
            CategoryStore.Categories.Clear();

            DataTable dt = db.GetData("SELECT * FROM Categories");

            foreach (DataRow row in dt.Rows)
            {
                CategoryStore.Categories.Add(new CategoryModel
                {
                    CategoryName = row["CategoryName"].ToString(),
                    Description = row["Description"].ToString(),
                    DateCreated = Convert.ToDateTime(row["DateCreated"])
                });
            }

            // 🔥 AUTO SYNC INVENTORY
            CategoryUpdated?.Invoke();

            RefreshInventoryCategory();
        }

        // =========================
        // AUTO REFRESH INVENTORY FORM
        // =========================
        private void RefreshInventoryCategory()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Inventory inv && !inv.IsDisposed)
                {
                    inv.LoadCategories();
                }
            }
        }

        // =========================
        // CLEAR
        // =========================
        private void ClearFields()
        {
            txtCategoryN.Clear();
            txtDescription.Clear();
            selectedId = 0;
        }

        // =========================
        // ADD
        // =========================
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (txtCategoryN.Text == "" || txtDescription.Text == "")
            {
                MessageBox.Show("Punan lahat ng fields!");
                return;
            }

            db.Execute(
                $"INSERT INTO Categories (CategoryName, Description, DateCreated) " +
                $"VALUES ('{txtCategoryN.Text}', '{txtDescription.Text}', NOW())"
            );

            LoadData();
            LoadToMemory();
            ClearFields();
        }

        // =========================
        // UPDATE
        // =========================
        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            db.Execute(
                $"UPDATE Categories SET " +
                $"CategoryName='{txtCategoryN.Text}', " +
                $"Description='{txtDescription.Text}' " +
                $"WHERE Id={selectedId}"
            );

            LoadData();
            LoadToMemory();
            ClearFields();
        }

        // =========================
        // DELETE
        // =========================
        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            db.Execute($"DELETE FROM Categories WHERE Id={selectedId}");

            LoadData();
            LoadToMemory();
            ClearFields();
        }

        // =========================
        // SELECT ROW
        // =========================
        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells["Id"].Value);

                txtCategoryN.Text = dgvCategory.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();
                txtDescription.Text = dgvCategory.Rows[e.RowIndex].Cells["Description"].Value.ToString();
            }
        }

        // =========================
        // SEARCH
        // =========================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCategory.DataSource = db.GetData(
                $"SELECT * FROM Categories " +
                $"WHERE CategoryName LIKE '%{txtSearch.Text}%' " +
                $"OR Description LIKE '%{txtSearch.Text}%'"
            );
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            new Dashboard().Show();
            this.Close();
        }

        private void txtDescription_TextChanged(object sender, EventArgs e) { }

        private void txtCategoryN_TextChanged(object sender, EventArgs e) { }

        private void btnSearch_MouseEnter(object sender, EventArgs e)
        {
            btnSearch.BackColor = Color.FromArgb(0, 70, 160); // dark blue hover
            btnSearch.ForeColor = Color.White;

            btnSearch.FlatAppearance.BorderSize = 2;
            btnSearch.FlatAppearance.BorderColor = Color.DeepSkyBlue;
        }

        private void btnSearch_MouseLeave(object sender, EventArgs e)
        {
            btnSearch.BackColor = Color.FromArgb(20, 20, 40); // dark blue default
            btnSearch.ForeColor = Color.LightBlue;

            btnSearch.FlatAppearance.BorderSize = 0;
        }
    }
}