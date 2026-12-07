namespace Backend.Models;

public class Bid
{
    public int BidId { get; set; }
    public decimal Amount { get; set; }
    public string BidderId { get; set; }
    public User Bidder { get; set; }
    public DateTime BidedAt { get; set; }
    public int ProductId { get; set; }
    public Product  Product { get; set; }
}
