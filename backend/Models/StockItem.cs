using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models
{
    public class StockItem
    {
        public int Id { get; set; }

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

        [Precision(10, 2)]
        [Range(typeof(decimal), "0.01", "9999999999")]
        public decimal Price { get; set; }

        // The Identity user who owns this stock
        [Required]
        public string FarmerId { get; set; } = "";
    }
}