using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        // DATABASE CONNECTION
        MySqlConnection conn = new MySqlConnection(
            "server=localhost;user id=root;password=;database=hardwarestoredb"
        );

        // FORMS
        private Category CategoryForm;
        private Inventory InventoryForm;
        private Cashier CashierForm;
        private User UserForm;
        private Reports ReportsForm;

        // NAVIGATION
        private void btnCategory_Click(object sender, EventArgs e) => OpenForm(ref CategoryForm);
        private void btnInventory_Click(object sender, EventArgs e) => OpenForm(ref InventoryForm);
        private void btnCashier_Click(object sender, EventArgs e) => OpenForm(ref CashierForm);
        private void btnUser_Click(object sender, EventArgs e) => OpenForm(ref UserForm);
        private void btnReports_Click(object sender, EventArgs e) => OpenForm(ref ReportsForm);

        private void OpenForm<T>(ref T form) where T : Form, new()
        {
            this.Hide();
            if (form == null || form.IsDisposed)
            {
                form = new T();
                form.FormClosed += (s, args) => { this.Show(); };
            }
            form.Show();
            form.BringToFront();
        }

        // DASHBOARD LOAD
        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Open();

                // TOTAL ITEMS IN INVENTORY
                MySqlCommand cmd1 = new MySqlCommand(
                    "SELECT COUNT(*) FROM inventory", conn);
                lblTotalProducts.Text = cmd1.ExecuteScalar().ToString();

                // LOW STOCKS (Stock <= 5)
                MySqlCommand cmd2 = new MySqlCommand(
                    "SELECT COUNT(*) FROM inventory WHERE Stock <= 5", conn);
                lblLowStocks.Text = cmd2.ExecuteScalar().ToString();

                // CATEGORIES (distinct categories in inventory)
                MySqlCommand cmd3 = new MySqlCommand(
                    "SELECT COUNT(DISTINCT Category) FROM inventory", conn);
                lblCategories.Text = cmd3.ExecuteScalar().ToString();

                // TODAY SALES (from Sales table)
                MySqlCommand cmd4 = new MySqlCommand(
                    @"SELECT IFNULL(SUM(TotalAmount),0) 
                      FROM Sales 
                      WHERE DATE(SaleDate) = CURDATE()", conn);
                lblTodaySales.Text = "₱" + cmd4.ExecuteScalar().ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }
}