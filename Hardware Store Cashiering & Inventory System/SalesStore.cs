using System;
using System.Collections.Generic;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public static class SalesStore
    {
        public static List<SalesModel> Sales = new List<SalesModel>();
    }
}    // 🔥 MODEL (structure ng bawat sale)
public class SalesModel
    {
        public DateTime Date { get; set; }
        public string InvoiceNo { get; set; }
        public string Customer { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Cashier { get; set; }
    }
