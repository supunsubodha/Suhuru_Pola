using System.Security.Claims;
using Backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(Roles = "Buyer")]
    public class MarketplaceController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public MarketplaceController(ApplicationDbContext db) => _db = db;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // 1. Place a bid on a stock
        [HttpPost("stocks/{stockId:int}/bids")]
        public async Task<IActionResult> PlaceBid(int stockId, PlaceBidDto dto)
        {
            var stock = await _db.Stocks.FindAsync(stockId);
            if (stock == null) return NotFound("Stock not found.");
            if (stock.Status != "Active") return BadRequest("Stock is not active.");
            if (stock.FarmerId == UserId) return BadRequest("You cannot bid on your own stock.");
            if (dto.Quantity > stock.QuantityAvailable) return BadRequest("Not enough quantity.");

            var bid = new Bid
            {
                StockId = stockId,
                BuyerId = UserId,
                Quantity = dto.Quantity,
                PricePerUnit = dto.PricePerUnit
            };

            _db.Bids.Add(bid);
            await _db.SaveChangesAsync();

            return Ok(new { bid.Id, bid.StockId, bid.Quantity, bid.PricePerUnit, bid.Status });
        }

        // 2. Buy, or request a purchase
        [HttpPost("orders")]
        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            var stock = await _db.Stocks.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == dto.StockId);
            if (stock == null) return NotFound("Stock not found.");
            if (stock.Status != "Active") return BadRequest("Stock is not active.");
            if (stock.FarmerId == UserId) return BadRequest("You cannot buy your own stock.");

            var unitPrice = stock.PricePerUnit;

            await using var transaction = await _db.Database.BeginTransactionAsync();

            if (dto.BidId != null)
            {
                var bid = await _db.Bids.AsNoTracking().FirstOrDefaultAsync(b =>
                    b.Id == dto.BidId && b.BuyerId == UserId && b.StockId == dto.StockId);

                if (bid == null) return NotFound("Bid not found.");
                if (bid.Quantity != dto.Quantity) return BadRequest("Quantity must match the bid.");

                // Use an accepted bid only once
                var used = await _db.Bids
                    .Where(b => b.Id == bid.Id && b.Status == "Accepted")
                    .ExecuteUpdateAsync(u => u.SetProperty(b => b.Status, "Ordered"));
                if (used == 0) return BadRequest("Bid is not accepted or was already used.");

                unitPrice = bid.PricePerUnit;
            }

            // Reduce stock only if enough is left, so two buyers cannot oversell it
            var updated = await _db.Stocks
                .Where(s => s.Id == dto.StockId && s.Status == "Active"
                            && s.QuantityAvailable >= dto.Quantity)
                .ExecuteUpdateAsync(u => u.SetProperty(
                    s => s.QuantityAvailable, s => s.QuantityAvailable - dto.Quantity));
            if (updated == 0) return BadRequest("Not enough quantity.");

            var order = new Order
            {
                StockId = dto.StockId,
                BidId = dto.BidId,
                BuyerId = UserId,
                Quantity = dto.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = unitPrice * dto.Quantity
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { order.Id, order.StockId, order.Quantity, order.TotalPrice, order.Status });
        }

        // 3. List the logged-in buyer's orders
        [HttpGet("orders/mine")]
        public async Task<IActionResult> MyOrders()
        {
            var orders = await _db.Orders
                .Where(o => o.BuyerId == UserId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    o.Id,
                    o.StockId,
                    ProductName = o.Stock!.ProductName,
                    o.Quantity,
                    o.UnitPrice,
                    o.TotalPrice,
                    o.Status,
                    o.CreatedAt
                })
                .ToListAsync();

            return Ok(orders);
        }
    }
}