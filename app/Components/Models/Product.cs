public class Product
{
    public int ProductId { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public User? Owner { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCategory { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string TypeOfMeasurement { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BasePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public User? CurrentBidder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProductBid> Bids { get; set; } = new();
}

public class ProductBid
{
    public int BidId { get; set; }
    public int ProductId { get; set; }
    public string BidderId { get; set; } = string.Empty;
    public User? Bidder { get; set; }
    public decimal BidAmount { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime BidedAt { get; set; }
}
