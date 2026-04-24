using HardwareStoreAPI.Models;
using System.ComponentModel.DataAnnotations;

public class Inventory
{
    [Key]
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; }  // ADD THIS (if you have Product table)

    public int Quantity { get; set; }
}