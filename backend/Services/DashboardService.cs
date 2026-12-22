namespace Backend.Services;

using Backend.DTOs;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FarmerSummaryDto> GetFarmerSummaryAsync(string Id)
    {
        var activeListings = await _context.Products
            .CountAsync(p => p.OwnerId == Id && p.IsActive);

        var pendingBids = await _context.Bids
            .CountAsync(b => b.Product != null
            && b.Product.OwnerId == Id
            && !b.IsAccepted);

        var totalEarnings = await _context.Bids
            .Where(b => b.Product != null
            && b.Product.OwnerId == Id
            && b.IsAccepted)
            .SumAsync(b => (decimal?)b.BidAmount) ?? 0;

        var feedbackCount = await _context.Feedbacks
            .CountAsync(f => f.UserId == Id);

        var averageRating = await _context.Feedbacks
            .Where(f => f.UserId == Id)
            .AverageAsync(f => (double?)f.Score) ?? 0;
        var recentBids = await _context.Bids
            .Where(b => b.Product != null && b.Product.OwnerId == Id)
            .OrderByDescending(b => b.BidedAt)
            .Take(5)
            .Select(b => new RecentBidItemDto
            {
                BidId = b.BidId,
                ProductId = b.ProductId,
                ProductName = b.Product!.ProductName,
                BidderName = b.Bidder!.UserName ?? string.Empty,
                BidAmount = b.BidAmount,
                TypeOfMeasurement = b.Product!.TypeOfMeasurement,
                Status = b.IsAccepted ? "Accepted" : "Pending",
                BidedAt = b.BidedAt
            })
            .ToListAsync();

        return new FarmerSummaryDto
        {
            ActiveListingsCount = activeListings,
            PendingBidsCount = pendingBids,
            TotalEarnings = totalEarnings,
            FeedbackCount = feedbackCount,
            AverageRating = averageRating,
            RecentBids = recentBids
        };
    }

    public async Task<BuyerSummaryDto> GetBuyerSummaryAsync(string Id)
    {
        var activeBids = await _context.Bids
            .CountAsync(b => b.BidderId == Id && !b.IsAccepted);

        var successfulPurchases = await _context.Bids
            .CountAsync(b => b.BidderId == Id && b.IsAccepted);

        var feedbackCount = await _context.Feedbacks
            .CountAsync(f => f.UserId == Id);

        var averageRating = await _context.Feedbacks
            .Where(f => f.UserId == Id)
            .AverageAsync(f => (double?)f.Score) ?? 0;

        var recentOffers = await _context.Bids
            .Where(b => b.BidderId == Id)
            .OrderByDescending(b => b.BidedAt)
            .Take(5)
            .Select(b => new RecentBidItemDto
            {
                BidId = b.BidId,
                ProductId = b.ProductId,
                ProductName = b.Product!.ProductName,
                BidderName = b.Bidder!.UserName ?? string.Empty,
                BidAmount = b.BidAmount,
                TypeOfMeasurement = b.Product!.TypeOfMeasurement,
                Status = b.IsAccepted ? "Accepted" : "Pending",
                BidedAt = b.BidedAt
            })
            .ToListAsync();

        return new BuyerSummaryDto
        {
            ActiveBidsCount = activeBids,
            SuccessfulPurchasesCount = successfulPurchases,
            FeedbackCount = feedbackCount,
            AverageRating = averageRating,
            RecentOffers = recentOffers
        };
    }
}