using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs;

public class  ProductDTO
{
    public int ProductId { get; set; }
    public string OwnerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCategory { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string TypeOfMeasurement { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal BasePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}