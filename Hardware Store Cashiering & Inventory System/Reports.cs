using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;
using Hardware_Store_Cashiering___Inventory_System;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
            this.Load += Reports_Load;

            SetupCashierGrid();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            cbxFrom.Items.Clear();
            cbxTo.Items.Clear();
            cbxReportType.Items.Clear();

            // REPORT TYPE
            cbxReportType.Items.Add("Cashier Report");
            cbxReportType.Items.Add("Category Report");
            cbxReportType.Items.Add("Inventory Report");
            cbxReportType.Items.Add("User Report");

            // DATE FILTER
            cbxFrom.Items.Add("Today");
            cbxFrom.Items.Add("This Week");
            cbxFrom.Items.Add("This Month");

            cbxTo.Items.Add("Today");
            cbxTo.Items.Add("This Week");
            cbxTo.Items.Add("This Month");

            cbxReportType.SelectedIndex = 0;
            cbxFrom.SelectedIndex = 0;
            cbxTo.SelectedIndex = 0;

            LoadReport(SalesStore.Sales);
        }

        // =========================
        // CASHIER GRID SETUP
        // =========================
        private void SetupCashierGrid()
        {
            dgvSalesReport.Columns.Clear();

            dgvSalesReport.Columns.Add("No", "No");
            dgvSalesReport.Columns.Add("Date", "Date");
            dgvSalesReport.Columns.Add("InvoiceNo", "Invoice No");
            dgvSalesReport.Columns.Add("Customer", "Customer");
            dgvSalesReport.Columns.Add("TotalAmount", "Total Amount");
            dgvSalesReport.Columns.Add("PaymentMethod", "Payment Method");
            dgvSalesReport.Columns.Add("Cashier", "Cashier");
        }

        // =========================
        // CATEGORY GRID SETUP
        // =========================
        private void SetupCategoryGrid()
        {
            dgvSalesReport.Columns.Clear();

            dgvSalesReport.Columns.Add("No", "No");
            dgvSalesReport.Columns.Add("Category", "Category Name");
            dgvSalesReport.Columns.Add("Description", "Description");
        }

        // =========================
        // INVENTORY GRID SETUP
        // =========================
        private void SetupInventoryGrid()
        {
            dgvSalesReport.Columns.Clear();

            dgvSalesReport.Columns.Add("No", "No");
            dgvSalesReport.Columns.Add("Product", "Product Name");
            dgvSalesReport.Columns.Add("Category", "Category");
            dgvSalesReport.Columns.Add("Price", "Price");
            dgvSalesReport.Columns.Add("Stock", "Stock");
        }

        // =========================
        // CASHIER REPORT
        // =========================
        private void LoadReport(List<SalesModel> list)
        {
            SetupCashierGrid();
            dgvSalesReport.Rows.Clear();

            int no = 1;

            foreach (var s in list)
            {
                dgvSalesReport.Rows.Add(
                    no++,
                    s.Date.ToString("yyyy-MM-dd"),
                    s.InvoiceNo,
                    s.Customer,
                    s.TotalAmount.ToString("0.00"),
                    s.PaymentMethod,
                    s.Cashier
                );
            }

            lblTotalTransactions.Text = list.Count.ToString();
            lblTotalSales.Text = list.Sum(x => x.TotalAmount).ToString("0.00");
            lblTotalProfit.Text = list.Sum(x => x.TotalAmount).ToString("0.00");
        }

        // =========================
        // CATEGORY REPORT
        // =========================
        private void LoadCategoryReport()
        {
            SetupCategoryGrid();
            dgvSalesReport.Rows.Clear();

            int no = 1;

            foreach (var c in CategoryStore.Categories)
            {
                dgvSalesReport.Rows.Add(no++, c.CategoryName, c.Description);
            }

            lblTotalTransactions.Text = CategoryStore.Categories.Count.ToString();
            lblTotalSales.Text = "0.00";
            lblTotalProfit.Text = "0.00";
        }

        // =========================
        // INVENTORY REPORT (FIXED + CONNECTED)
        // =========================
        private void LoadInventoryReport()
        {
            SetupInventoryGrid();
            dgvSalesReport.Rows.Clear();

            Inventory inv = new Inventory();
            DataTable dt = inv.GetInventoryReport();

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No inventory data found.");
                return;
            }

            int no = 1;

            foreach (DataRow r in dt.Rows)
            {
                dgvSalesReport.Rows.Add(
                    no++,
                    r["ProductName"].ToString(),
                    r["Category"].ToString(),
                    r["Price"].ToString(),
                    r["Stock"].ToString()
                );
            }

            lblTotalTransactions.Text = dt.Rows.Count.ToString();
            lblTotalSales.Text = "0.00";
            lblTotalProfit.Text = "0.00";
        }

        // =========================
        // GENERATE BUTTON
        // =========================
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string type = cbxReportType.Text;

            if (type == "Cashier Report")
            {
                LoadReport(SalesStore.Sales);
            }
            else if (type == "Category Report")
            {
                LoadCategoryReport();
            }
            else if (type == "Inventory Report")
            {
                LoadInventoryReport();
            }
            else if (type == "User Report")
            {
                MessageBox.Show("User Report not yet connected.");
            }
        }

        // =========================
        // COMBOBOX AUTO SWITCH
        // =========================
        private void cbxReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnGenerateReport.PerformClick();
        }

        private void UpdateSummary()
        {
            int totalTransactions = dgvSalesReport.Rows.Count;

            decimal totalSales = 0;

            foreach (DataGridViewRow row in dgvSalesReport.Rows)
            {
                if (row.Cells["TotalAmount"] != null &&
                    row.Cells["TotalAmount"].Value != null)
                {
                    decimal amount;
                    if (decimal.TryParse(row.Cells["TotalAmount"].Value.ToString(), out amount))
                    {
                        totalSales += amount;
                    }
                }
            }

            lblTotalTransactions.Text = totalTransactions.ToString();
            lblTotalSales.Text = totalSales.ToString("0.00");

            // temporary profit = sales (pwede mo palitan later)
            lblTotalProfit.Text = totalSales.ToString("0.00");
        }
    }
}