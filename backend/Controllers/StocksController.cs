using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StocksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StocksController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? FarmerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: api/stocks
        [HttpGet]
        public async Task<IActionResult> GetStocks()
        {
            if (FarmerId == null)
                return Unauthorized();

            var stocks = await _context.Stocks
                .Where(s => s.FarmerId == FarmerId)
                .OrderBy(s => s.ProductName)
                .ToListAsync();

            return Ok(stocks);
        }

        // POST: api/stocks
        [HttpPost]
        public async Task<IActionResult> AddStock(StockRequest request)
        {
            if (FarmerId == null)
                return Unauthorized();

            var stock = new StockItem
            {
                ProductName = request.ProductName.Trim(),
                Category = request.Category,
                Quantity = request.Quantity,
                Unit = request.Unit,
                Price = request.Price,
                FarmerId = FarmerId
            };

            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetStocks),
                new { id = stock.Id },
                stock
            );
        }

        // PUT: api/stocks/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStock(
            int id, StockRequest request)
        {
            if (FarmerId == null)
                return Unauthorized();

            var stock = await _context.Stocks.FirstOrDefaultAsync(
                s => s.Id == id && s.FarmerId == FarmerId
            );

            if (stock == null)
                return NotFound();

            stock.ProductName = request.ProductName.Trim();
            stock.Category = request.Category;
            stock.Quantity = request.Quantity;
            stock.Unit = request.Unit;
            stock.Price = request.Price;

            await _context.SaveChangesAsync();

            return Ok(stock);
        }

        // DELETE: api/stocks/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            if (FarmerId == null)
                return Unauthorized();

            var stock = await _context.Stocks.FirstOrDefaultAsync(
                s => s.Id == id && s.FarmerId == FarmerId
            );

            if (stock == null)
                return NotFound();

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class StockRequest
    {
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "";

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = "kg";

        [Range(typeof(decimal), "0.01", "9999999999")]
        public decimal Price { get; set; }
    }
}