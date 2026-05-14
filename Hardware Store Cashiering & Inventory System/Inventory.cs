using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Inventory : Form
    {
        Database db = new Database();
        int selectedId = 0;

        public Inventory()
        {
            InitializeComponent();

            LoadData();

            // 🔥 SAFE EVENT SUBSCRIBE (NO DUPLICATE)
            Category.CategoryUpdated -= LoadCategories;
            Category.CategoryUpdated += LoadCategories;

            // 🔥 FORCE INITIAL LOAD PARA HINDI BLANK
            LoadCategories();
        }

        // =========================
        // LOAD DATA GRID
        // =========================
        private void LoadData()
        {
            dgvInventory.DataSource = db.GetData("SELECT * FROM Inventory");
        }

        // =========================
        // FOR REPORTS
        // =========================
        public DataTable GetInventoryReport()
        {
            return db.GetData("SELECT * FROM Inventory");
        }

        // =========================
        // CLEAR FIELDS
        // =========================
        private void ClearFields()
        {
            txtProductN.Clear();
            cbxCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtStock.Clear();
            selectedId = 0;
        }

        // =========================
        // REFRESH CASHIER
        // =========================
        private void RefreshCashier()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Cashier cash)
                {
                    cash.RefreshProducts();
                }
            }
        }

        // =========================
        // ADD PRODUCT
        // =========================
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (txtProductN.Text == "" || cbxCategory.Text == "" ||
                txtPrice.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Punan lahat ng fields!");
                return;
            }

            db.Execute(
                $"INSERT INTO Inventory (ProductName, Category, Price, Stock, DateAdded) " +
                $"VALUES ('{txtProductN.Text}', '{cbxCategory.Text}', {txtPrice.Text}, {txtStock.Text}, NOW())"
            );

            LoadData();
            ClearFields();
            RefreshCashier();
        }

        // =========================
        // UPDATE PRODUCT
        // =========================
        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            db.Execute(
                $"UPDATE Inventory SET " +
                $"ProductName='{txtProductN.Text}', " +
                $"Category='{cbxCategory.Text}', " +
                $"Price={txtPrice.Text}, " +
                $"Stock={txtStock.Text} " +
                $"WHERE Id={selectedId}"
            );

            LoadData();
            ClearFields();
            RefreshCashier();
        }

        // =========================
        // DELETE PRODUCT
        // =========================
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            db.Execute($"DELETE FROM Inventory WHERE Id={selectedId}");

            LoadData();
            ClearFields();
            RefreshCashier();
        }

        // =========================
        // SELECT ROW
        // =========================
        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dgvInventory.Rows[e.RowIndex].Cells["Id"].Value);

                txtProductN.Text = dgvInventory.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                cbxCategory.Text = dgvInventory.Rows[e.RowIndex].Cells["Category"].Value.ToString();
                txtPrice.Text = dgvInventory.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                txtStock.Text = dgvInventory.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
            }
        }

        // =========================
        // SEARCH PRODUCT
        // =========================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvInventory.DataSource = db.GetData(
                $"SELECT * FROM Inventory " +
                $"WHERE ProductName LIKE '%{txtSearch.Text}%' " +
                $"OR Category LIKE '%{txtSearch.Text}%'"
            );
        }

        // =========================
        // LOAD + SYNC CATEGORIES
        // =========================
        private void Inventory_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        // 🔥 CATEGORY LOADER (FIXED + FALLBACK)
        public void LoadCategories()
        {
            cbxCategory.Items.Clear();

            // 🔥 IF MEMORY IS EMPTY, LOAD FROM DB
            if (CategoryStore.Categories == null || CategoryStore.Categories.Count == 0)
            {
                DataTable dt = db.GetData("SELECT CategoryName FROM Categories");

                foreach (DataRow row in dt.Rows)
                {
                    cbxCategory.Items.Add(row["CategoryName"].ToString());
                }

                return;
            }

            // 🔥 LOAD FROM MEMORY
            foreach (var c in CategoryStore.Categories)
            {
                cbxCategory.Items.Add(c.CategoryName);
            }
        }

        // =========================
        // CLOSE FORM
        // =========================
        private void btnX_Click(object sender, EventArgs e)
        {
            new Dashboard().Show();
            this.Close();
        }

        private void Inventory_Activated(object sender, EventArgs e)
        {
            LoadCategories();
        }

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