using HardwareStoreAPI.Data;
using HardwareStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HardwareStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSale(List<SaleItem> items)
        {
            if (items == null || items.Count == 0)
                return BadRequest("No items");

            decimal total = items.Sum(i => i.Price * i.Quantity);

            var sale = new Sale
            {
                TotalAmount = total
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            foreach (var item in items)
            {
                item.SaleId = sale.SaleId;
                _context.SaleItems.Add(item);

                // bawas stock
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Sale Completed", saleId = sale.SaleId });
        }
    }
}