using System.Collections.Generic;
using Hardware_Store_Cashiering___Inventory_System;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public static class InventoryStore
    {
        public static List<InventoryModel> Items = new List<InventoryModel>();
    }

    public class InventoryModel
    {
        public string ProductName { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
    }
}