namespace Backend.Models;

public class Bid
{
    public int BidId { get; set; }

    public int ProductId { get; set; }
    public Product?  Product { get; set; }

    public string BidderId { get; set; }
    public User? Bidder { get; set; }

    public decimal BidAmount { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime BidedAt { get; set; }
}
