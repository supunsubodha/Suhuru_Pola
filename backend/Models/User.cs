using Microsoft.AspNetCore.Identity;
namespace Backend.Models
{
    public class User : IdentityUser
    {
        public string NIC { get; set; }=string.Empty;
        public bool IsVerified { get; set; }
    }
}


public class Stock
{
    public int Id { get; set; }
    public string FarmerId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityAvailable { get; set; }
    public decimal PricePerUnit { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class Bid
{
    public int Id { get; set; }
    public int StockId { get; set; }
    public Stock? Stock { get; set; }
    public string BuyerId { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal PricePerUnit { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class Order
{
    public int Id { get; set; }
    public int StockId { get; set; }
    public Stock? Stock { get; set; }
    public int? BidId { get; set; }
    public string BuyerId { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
namespace Backend.Dtos
{
    using System.ComponentModel.DataAnnotations;

    public class PlaceBidDto
    {
        [Range(0.01, double.MaxValue)] public decimal Quantity { get; set; }
        [Range(0.01, double.MaxValue)] public decimal PricePerUnit { get; set; }
    }

    public class CreateOrderDto
    {
        [Required] public int StockId { get; set; }
        [Range(0.01, double.MaxValue)] public decimal Quantity { get; set; }
        public int? BidId { get; set; }
    }

    public class CreateStockDto
    {
        [Required] public string ProductName { get; set; } = string.Empty;
        [Range(0.01, double.MaxValue)] public decimal QuantityAvailable { get; set; }
        [Range(0.01, double.MaxValue)] public decimal PricePerUnit { get; set; }
    }
}