using System.ComponentModel.DataAnnotations;

namespace HardwareStoreAPI.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}