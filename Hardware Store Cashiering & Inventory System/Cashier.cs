using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;


using Hardware_Store_Cashiering___Inventory_System;
namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class Cashier : Form
    {
        Database db = new Database();
        CashierService service = new CashierService();

        private bool isCheckedOut = false;

        public Cashier()
        {
            InitializeComponent();
            this.Load += Cashier_Load;
        }

        private int receiptNumber = 1000;
        public class CartModel
        {
            public string Product { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total => Quantity * Price;
        }



        private List<List<CartModel>> heldSales = new List<List<CartModel>>();

        private List<CartModel> cart = new List<CartModel>();

        private void Cashier_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadCart();
            LoadPaymentMethods();

            dgvCashier.CellClick += dgvCashier_CellClick;
            dgvCurrentSale.CellClick += dgvCurrentSale_CellClick;
        }

        private void LoadPaymentMethods()
        {
            cbxPaymentMethod.Items.Clear();
            cbxPaymentMethod.Items.Add("Cash");
            cbxPaymentMethod.Items.Add("GCash");
            cbxPaymentMethod.Items.Add("PayMaya");
            cbxPaymentMethod.Items.Add("Card");
            cbxPaymentMethod.SelectedIndex = 0;
        }

        // =========================
        // LOAD PRODUCTS (WITH COLOR)
        // =========================
        private void LoadProducts()
        {
            DataTable dt = service.GetProducts();

            dgvCashier.DataSource = null;
            dgvCashier.Columns.Clear();
            dgvCashier.DataSource = dt;

            DataGridViewButtonColumn btnAdd = new DataGridViewButtonColumn();
            btnAdd.Name = "Add";
            btnAdd.Text = "+ Add";
            btnAdd.UseColumnTextForButtonValue = true;

            dgvCashier.Columns.Add(btnAdd);

            // 🔥 COLOR + DISABLE LOGIC
            foreach (DataGridViewRow row in dgvCashier.Rows)
            {
                if (row.Cells["Stock"].Value != null)
                {
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);

                    if (stock <= 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.Red;

                        row.Cells["Add"].ReadOnly = true;
                        row.Cells["Add"].Value = "X";
                    }
                    else if (stock <= 5)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        row.DefaultCellStyle.ForeColor = Color.DarkOrange;
                    }
                }
            }

            dgvCashier.Refresh();
        }

        public void RefreshProducts()
        {
            LoadProducts();
        }

        // =========================
        // CART
        // =========================

        private List<CartModel> lastReceipt = new List<CartModel>();
        private string lastTotal = "0.00";
        private string lastChange = "0.00";
        private void LoadCart()
        {
            dgvCurrentSale.DataSource = null;
            dgvCurrentSale.Columns.Clear();
            dgvCurrentSale.DataSource = cart;

            dgvCurrentSale.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "Minus",
                Text = "-",
                UseColumnTextForButtonValue = true
            });

            dgvCurrentSale.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "Plus",
                Text = "+",
                UseColumnTextForButtonValue = true
            });

            UpdateTotals();
        }

        public static string CurrentRole;

        // =========================
        // ADD TO CART
        // =========================
        private void dgvCashier_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvCashier.Columns[e.ColumnIndex].Name == "Add")
            {
                string product = dgvCashier.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                decimal price = Convert.ToDecimal(dgvCashier.Rows[e.RowIndex].Cells["Price"].Value);
                int stock = Convert.ToInt32(dgvCashier.Rows[e.RowIndex].Cells["Stock"].Value);

                if (stock <= 0)
                {
                    MessageBox.Show("Out of Stock!");
                    return;
                }

                var existing = cart.FirstOrDefault(x => x.Product == product);

                if (existing != null)
                    existing.Quantity++;
                else
                    cart.Add(new CartModel { Product = product, Quantity = 1, Price = price });

                LoadCart();
            }
        }

        // =========================
        // CART +/- 
        // =========================
        private void dgvCurrentSale_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = cart[e.RowIndex];

            if (dgvCurrentSale.Columns[e.ColumnIndex].Name == "Plus")
                item.Quantity++;

            if (dgvCurrentSale.Columns[e.ColumnIndex].Name == "Minus")
            {
                if (item.Quantity > 1)
                    item.Quantity--;
                else
                    cart.RemoveAt(e.RowIndex);
            }

            LoadCart();
        }

        // =========================
        // TOTALS
        // =========================
        private void UpdateTotals()
        {
            if (isCheckedOut) return;

            decimal subtotal = cart.Sum(x => x.Total);

            decimal discountPercent = 0;
            decimal.TryParse(txtDiscount.Text, out discountPercent);

            decimal discountAmount = subtotal * (discountPercent / 100);
            decimal vat = subtotal * 0.12m;

            decimal grandTotal = subtotal + vat - discountAmount;

            lblSubPrice.Text = subtotal.ToString("0.00");
            lblTDiscount.Text = discountAmount.ToString("0.00");
            lblVatP.Text = vat.ToString("0.00");
            lblTotal.Text = grandTotal.ToString("0.00");

            ComputeChange();
        }

        private void ComputeChange()
        {
            if (isCheckedOut) return;

            decimal grandTotal = 0;
            decimal amountTendered = 0;

            decimal.TryParse(lblTotal.Text, out grandTotal);
            decimal.TryParse(txtAmountT.Text, out amountTendered);

            decimal change = amountTendered - grandTotal;

            lblChange.Text = change < 0 ? "0.00" : change.ToString("0.00");
        }

        private void txtAmountT_TextChanged(object sender, EventArgs e)
        {
            ComputeChange();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        // =========================
        // CHECKOUT
        // =========================
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;

            decimal grandTotal = Convert.ToDecimal(lblTotal.Text);

            if (!decimal.TryParse(txtAmountT.Text, out decimal amount))
            {
                MessageBox.Show("Invalid payment.");
                return;
            }



            if (amount < grandTotal)
            {
                MessageBox.Show("Insufficient payment.");
                return;
            }

            SalesStore.Sales.Add(new SalesModel
            {
                Date = DateTime.Now,
                InvoiceNo = "INV-" + DateTime.Now.Ticks,
                Customer = "Walk-in",
                TotalAmount = grandTotal,
                PaymentMethod = cbxPaymentMethod.Text,
                Cashier = CurrentRole ?? "Admin"
            });

            decimal change = amount - grandTotal;

            isCheckedOut = true;

            // =========================
            // SAVE LAST RECEIPT (ETO IMPORTANT)
            // =========================
            lastReceipt = cart
                .Select(x => new CartModel
                {
                    Product = x.Product,
                    Quantity = x.Quantity,
                    Price = x.Price
                })
                .ToList();

            lastTotal = lblTotal.Text;
            lastChange = change.ToString("0.00");

            // =========================
            // STOCK UPDATE
            // =========================
            foreach (var item in cart)
            {
                DataTable dt = db.GetData($"SELECT Stock FROM Inventory WHERE ProductName = '{item.Product}'");

                if (dt.Rows.Count > 0)
                {
                    int stock = Convert.ToInt32(dt.Rows[0]["Stock"]);

                    if (stock < item.Quantity)
                    {
                        MessageBox.Show($"Not enough stock for {item.Product}");
                        isCheckedOut = false;
                        return;
                    }

                    db.Execute(
                        $"UPDATE Inventory SET Stock = Stock - {item.Quantity} " +
                        $"WHERE ProductName = '{item.Product}'"
                    );
                }
            }

            lblChange.Text = change.ToString("0.00");

            MessageBox.Show($"Sale Completed!\nChange: {change:0.00}");



            // =========================
            // CLEAR NA (OK NA KASI MAY COPY NA)
            // =========================
            cart.Clear();
            LoadCart();
            LoadProducts();

            txtAmountT.Clear();
            txtDiscount.Clear();

            isCheckedOut = false;
        }

        // =========================
        // OTHER BUTTONS
        // =========================
        private void btnHoldSale_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("No items to hold.");
                return;
            }

            // SAVE CURRENT CART
            heldSales.Add(cart.Select(x => new CartModel
            {
                Product = x.Product,
                Quantity = x.Quantity,
                Price = x.Price
            }).ToList());

            // CLEAR UI CART
            cart.Clear();
            LoadCart();

            MessageBox.Show("Sale Held Successfully!");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCurrentSale.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvCurrentSale.SelectedRows)
                    cart.RemoveAt(row.Index);

                LoadCart();
            }
        }
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        private void Cashier_Click(object sender, EventArgs e)
        {
            pnlReceipt.Visible = false;
        }
        // =========================
        // PRINT
        // =========================
        // =========================
        // PRINT RECEIPT
        // =========================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lastReceipt.Count == 0)
            {
                MessageBox.Show("No receipt available.");
                return;
            }

            ReceiptForm receipt = new ReceiptForm(
                lastReceipt,
                lastTotal,
                lastChange
            );

            receipt.ShowDialog();
        }


        // =========================
        // PRINT DESIGN
        // =========================


        private void pnlReceipt_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvCurrentSale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnResumeSale_Click(object sender, EventArgs e)
        {
            if (heldSales.Count == 0)
            {
                MessageBox.Show("No held sales to resume.");
                return;
            }

            // GET FIRST HELD SALE
            cart = heldSales[0];

            // REMOVE FROM HELD LIST AFTER RESTORE
            heldSales.RemoveAt(0);

            LoadCart();

            MessageBox.Show("Held sale resumed!");
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }





        // =========================
        // 🔥 ADDED: GLOBAL SALES STORAGE (FOR REPORTS)
        // =========================



        private void btnX_Click(object sender, EventArgs e)
        {
            if (UserSession.Role == "Cashier")
            {
                Application.Exit();
            }
            else if (UserSession.Role == "Admin")
            {
                Dashboard dash = new Dashboard();
                dash.Show();
                this.Close();
            }
        }
    }
}

