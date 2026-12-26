
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using Backend.Models;
using Backend.Data;
using Backend.DTOs;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Buyer")]
public class MarketplaceController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MarketplaceController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 1. PLACE A BID ON A STOCK
    // ==========================================

    [HttpPost("bid")]
    public async Task<IActionResult> PlaceBid(
        [FromBody] PlaceBidDto model)
    {
        var buyerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(buyerId))
            return Unauthorized();

        if (model.BidAmount <= 0)
            return BadRequest("Bid amount must be greater than zero.");

        var product = await _context.Products
            .FirstOrDefaultAsync(p =>
                p.ProductId == model.ProductId);

        if (product == null)
            return NotFound("Product not found.");

        if (!product.IsActive)
            return BadRequest("This product is not available.");

        if (product.OwnerId == buyerId)
            return BadRequest("You cannot bid on your own product.");

        if (model.BidAmount <= product.CurrentPrice)
            return BadRequest(
                "Your bid must be higher than the current price.");

        var buyer = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == buyerId);

        if (buyer == null)
            return Unauthorized();

        var bid = new Bid
        {
            ProductId = product.ProductId,
            BidderId = buyerId,
            BidAmount = model.BidAmount,
            IsAccepted = false,
            BidedAt = DateTime.UtcNow
        };

        product.CurrentPrice = model.BidAmount;
        product.CurrentBidder = buyer;

        _context.Bids.Add(bid);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Bid placed successfully!",
            bid.BidId,
            bid.ProductId,
            bid.BidAmount,
            bid.BidedAt
        });
    }


    // ==========================================
    // 2. REQUEST A PURCHASE
    // ==========================================

    [HttpPost("purchase")]
    public async Task<IActionResult> RequestPurchase(
        [FromBody] PurchaseRequestDto model)
    {
        var buyerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(buyerId))
            return Unauthorized();

        if (model.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        var product = await _context.Products
            .FirstOrDefaultAsync(p =>
                p.ProductId == model.ProductId);

        if (product == null)
            return NotFound("Product not found.");

        if (!product.IsActive)
            return BadRequest("This product is not available.");

        if (product.OwnerId == buyerId)
            return BadRequest("You cannot purchase your own product.");

        if (model.Quantity > product.Quantity)
            return BadRequest("Insufficient stock quantity.");

        var unitPrice = product.CurrentPrice > 0
            ? product.CurrentPrice
            : product.BasePrice;

        if (unitPrice <= 0)
            return BadRequest("Product price is invalid.");

        var order = new Order
        {
            ProductId = product.ProductId,
            BuyerId = buyerId,
            Quantity = model.Quantity,
            UnitPrice = unitPrice,
            TotalPrice = model.Quantity * unitPrice,
            Status = OrderStatus.Pending,
            RequestedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Purchase request submitted successfully!",
            order.OrderId,
            order.ProductId,
            order.Quantity,
            order.UnitPrice,
            order.TotalPrice,
            order.Status,
            order.RequestedAt
        });
    }


    // ==========================================
    // 3. LIST BUYER'S ORDERS
    // ==========================================

    [HttpGet("orders")]
    public async Task<IActionResult> GetBuyerOrders()
    {
        var buyerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(buyerId))
            return Unauthorized();

        var orders = await _context.Orders
            .Where(o => o.BuyerId == buyerId)
            .Include(o => o.Product)
            .OrderByDescending(o => o.RequestedAt)
            .Select(o => new
            {
                o.OrderId,
                o.ProductId,
                ProductName = o.Product!.ProductName,
                o.Quantity,
                o.UnitPrice,
                o.TotalPrice,
                o.Status,
                o.RequestedAt
            })
            .ToListAsync();

        return Ok(orders);
    }
}
