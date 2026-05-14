using System.Data;

namespace Hardware_Store_Cashiering___Inventory_System
{
    public class CashierService
    {
        private Database db = new Database();

        // 🔥 Get products for cashier
        public DataTable GetProducts()
        {
            return db.GetData(
                "SELECT ProductName, Category, Price, Stock FROM Inventory"
            );


        }
    }
}

