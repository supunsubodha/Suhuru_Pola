using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public enum OrderStatus
{
    Pending,
    Accepted,
    Rejected,
    Completed,
    Cancelled
}

public class Order
{
    public int OrderId { get; set; }

    // Product details
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    // Buyer details
    public string BuyerId { get; set; } = string.Empty;
    public User? Buyer { get; set; }

    // Purchase details
    [Precision(18, 3)]
    public decimal Quantity { get; set; }

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    [Precision(18, 2)]
    public decimal TotalPrice { get; set; }

    // Order status
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}