    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Hardware_Store_Cashiering___Inventory_System
    {
        public class ReportService
        {
            // 🔥 CASHIER REPORT (Sales)
            public List<SalesModel> GetCashierReport(DateTime from, DateTime to)
            {
                return SalesStore.Sales
                    .Where(s => s.Date >= from && s.Date <= to)
                    .ToList();
            }

            // 🔥 INVENTORY REPORT (placeholder muna)
            public List<string> GetInventoryReport()
            {
                return new List<string> { "Sample Inventory 1", "Sample Inventory 2" };
            }

            // 🔥 CATEGORY REPORT (placeholder muna)
            public List<string> GetCategoryReport()
            {
                return new List<string> { "Category A", "Category B" };
            }
        }
    }