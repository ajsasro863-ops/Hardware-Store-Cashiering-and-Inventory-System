    using System;
    using System.Collections.Generic;
using Hardware_Store_Cashiering___Inventory_System;

namespace Hardware_Store_Cashiering___Inventory_System
    {
        public static class CategoryStore
        {
            public static List<CategoryModel> Categories = new List<CategoryModel>();
        }

        public class CategoryModel
        {
            public string CategoryName { get; set; }
            public string Description { get; set; }
            public DateTime DateCreated { get; set; }
        }
    }