using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class StockRequest
    {
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "";

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = "kg";

        [Range(typeof(decimal), "0.01", "9999999999")]
        public decimal Price { get; set; }
    }
}
