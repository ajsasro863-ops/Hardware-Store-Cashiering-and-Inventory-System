using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public partial class ReceiptForm : Form
    {
        private List<Cashier.CartModel> items;
        private string total;
        private string change;

        public ReceiptForm(List<Cashier.CartModel> data, string total, string change)
        {
            InitializeComponent();

            this.items = data;
            this.total = total;
            this.change = change;

            LoadReceipt();
        }

        private void LoadReceipt()
        {
            forP.Clear();

            // IMPORTANT: FIX ALIGNMENT
            forP.Font = new Font("Consolas", 10);

            // =========================
            // HEADER (CENTER)
            // =========================
            forP.SelectionAlignment = HorizontalAlignment.Center;
            forP.AppendText("HARDWARE STORE\n");
            forP.AppendText("Cebu City\n");
            forP.AppendText("================================\n");

            // =========================
            // INFO
            // =========================
            forP.AppendText($"DATE   : {DateTime.Now:yyyy-MM-dd hh:mm tt}\n");
            forP.AppendText($"CASHIER: ADMIN\n");
            forP.AppendText("--------------------------------\n");

            // =========================
            // TABLE HEADER
            // =========================
            forP.SelectionAlignment = HorizontalAlignment.Left;
            forP.AppendText($"{"ITEM",-12}{"QTY",5}{"PRICE",10}{"TOTAL",10}\n");
            forP.AppendText("--------------------------------\n");

            // =========================
            // ITEMS
            // =========================
            foreach (var item in items)
            {
                string name = item.Product.Length > 12
                    ? item.Product.Substring(0, 12)
                    : item.Product;

                forP.AppendText(
                    $"{name,-12}{item.Quantity,5}{item.Price,10:0.00}{item.Total,10:0.00}\n"
                );
            }

            // =========================
            // TOTAL SECTION
            // =========================
            forP.AppendText("--------------------------------\n");
            forP.SelectionAlignment = HorizontalAlignment.Right;

            forP.AppendText($"TOTAL   : {total}\n");
            forP.AppendText($"CHANGE  : {change}\n");

            // =========================
            // FOOTER (CENTER)
            // =========================
            forP.SelectionAlignment = HorizontalAlignment.Center;

            forP.AppendText("\n================================\n");
            forP.AppendText("THANK YOU FOR SHOPPING!\n");

            // =========================
            // BARCODE STYLE + TXN ID
            // =========================
            forP.AppendText("\n||| ||| || ||||| || ||| |||\n");

            string txnId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            forP.AppendText($"TXN ID: {txnId}\n");
        }
    }
}