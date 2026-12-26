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
    public List<Bid> Bids { get; set; } = new();
}
