using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Services;

public record ServiceResult(int Status, object Body);

public class MarketplaceService : IMarketplaceService
{
    private readonly ApplicationDbContext _context;

    public MarketplaceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult> PlaceBidAsync(string buyerId, PlaceBidDto model)
    {
        if (model.BidAmount <= 0)
            return new(400, "Bid amount must be greater than zero.");

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == model.ProductId);

        if (product == null)
            return new(404, "Product not found.");
        if (!product.IsActive)
            return new(400, "This product is not available.");
        if (product.OwnerId == buyerId)
            return new(400, "You cannot bid on your own product.");
        if (model.BidAmount <= product.CurrentPrice)
            return new(400, "Your bid must be higher than the current price.");

        var buyer = await _context.Users.FirstOrDefaultAsync(u => u.Id == buyerId);
        if (buyer == null)
            return new(401, "User not found.");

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

        return new(200, new
        {
            Message = "Bid placed successfully!",
            bid.BidId,
            bid.ProductId,
            bid.BidAmount,
            bid.BidedAt
        });
    }

    public async Task<ServiceResult> GetInterestedBuyersAsync(string farmerId)
    {
        var buyers = await (
            from b in _context.Bids
            join p in _context.Products on b.ProductId equals p.ProductId
            join u in _context.Users on b.BidderId equals u.Id
            where p.OwnerId == farmerId
            orderby b.BidedAt descending
            select new
            {
                p.ProductId,
                p.ProductName,
                b.BidAmount,
                b.BidedAt,
                u.UserName,
                u.Email,
                u.PhoneNumber
            }).ToListAsync();

        return new(200, buyers);
    }

        public async Task<ServiceResult> GetProductsAsync()
    {
        var products = await _context.Products
            .Where(p => p.IsActive)
            .Select(p => new { p.ProductId, p.ProductName, p.Quantity, p.BasePrice, p.CurrentPrice })
            .ToListAsync();

        return new(200, products);
    }

    public async Task<ServiceResult> GetProductAsync(int id)
    {
        var product = await _context.Products
            .Where(p => p.ProductId == id && p.IsActive)
            .Select(p => new { p.ProductId, p.ProductName, p.Quantity, p.BasePrice, p.CurrentPrice })
            .FirstOrDefaultAsync();

        if (product == null)
            return new(404, "Product not found.");

        return new(200, product);
    }

    public async Task<ServiceResult> GetMyBidsAsync(string buyerId)
    {
        var bids = await (
            from b in _context.Bids
            join p in _context.Products on b.ProductId equals p.ProductId
            where b.BidderId == buyerId
            orderby b.BidedAt descending
            select new { b.BidId, p.ProductId, p.ProductName, b.BidAmount, b.BidedAt, b.IsAccepted }
        ).ToListAsync();

        return new(200, bids);
    }
}