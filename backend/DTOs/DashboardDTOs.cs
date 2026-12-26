namespace Backend.DTOs
{
    public class FarmerSummaryDto
    {
        public int ActiveListingsCount { get; set; }
        public int PendingBidsCount { get; set; }
        public decimal TotalEarnings { get; set; }
        public int FeedbackCount { get; set; }
        public double AverageRating { get; set; }
        public List<RecentBidItemDto> RecentBids { get; set; } = new();
    }

    public class BuyerSummaryDto
    {
        public int ActiveBidsCount { get; set; }
        public int SuccessfulPurchasesCount { get; set; }
        public int FeedbackCount { get; set; }
        public double AverageRating { get; set; }
        public List<RecentBidItemDto> RecentOffers { get; set; } = new();
    }

    public class RecentBidItemDto
    {
        public int BidId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string BidderName { get; set; } = string.Empty;
        public decimal BidAmount { get; set; }
        public string TypeOfMeasurement { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime BidedAt { get; set; }
    }
}