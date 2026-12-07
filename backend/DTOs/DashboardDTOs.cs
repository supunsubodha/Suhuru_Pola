using Backend.Models;
namespace Backend.DTOs;
public class FarmerSummaryDTO
{
    public int ActiveListingsCount { get; set; }
    public int PendingBidsCounts { get; set; }
    public decimal ProfileFeedbackRating { get; set; }
    public List<Bid> RecentBids { get; set; } = new();
}
public class BuyerSummaryDTO
{
    public decimal ProfileFeedbackScore { get; set; }
    public int MyBids { get; set; }
    public int SavedListings { get; set; }
    public int SuccessfulPurchases { get; set; }
}