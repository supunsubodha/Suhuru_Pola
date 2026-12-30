using Backend.Data;
using Backend.Models;
using Backend.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Roles = "Farmer")]
    public class StocksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StocksController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? FarmerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: api/stocks
           
         
        [HttpGet("stocks")]
        [Authorize(Roles = "Farmer")]
        public async Task<ActionResult<List<ProductDTO>>> GetStocks()
        
        {
            if (FarmerId == null)
                return Unauthorized();

            var products = await _context.Products
                .Where(s => s.OwnerId == FarmerId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new ProductDTO
                {
                    ProductId = s.ProductId,
                    OwnerId = s.OwnerId,
                    ProductName = s.ProductName,
                    ProductCategory = s.ProductCategory,
                    Location = s.Location,
                    TypeOfMeasurement = s.TypeOfMeasurement,
                    Quantity = s.Quantity,
                    BasePrice = s.BasePrice,
                    CurrentPrice = s.CurrentPrice,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            return Ok(products);
        }

        // POST: api/stocks
           
   
        [HttpPost("AddStock")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> AddStock(ProductDTO request)
        {
            if (FarmerId == null)
                return Unauthorized();

            var product = new Product
            {
                OwnerId = FarmerId,
                ProductName = request.ProductName.Trim(),
                ProductCategory = request.ProductCategory,
                Location = request.Location,
                TypeOfMeasurement = request.TypeOfMeasurement,
                Quantity = request.Quantity,
                BasePrice = request.BasePrice,
                CurrentPrice = request.CurrentPrice,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return StatusCode(201);
        }

        // PUT: api/stocks/5
            
    
        [HttpPut("UpdateStock/{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<ActionResult<ProductDTO>> UpdateStock(int id, ProductDTO request)
        {
            if (FarmerId == null)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(request.ProductName))
                return BadRequest("Product name is required.");

            var product = await _context.Products.FirstOrDefaultAsync(
                p => p.ProductId == id && p.OwnerId == FarmerId
            );

            if (product == null)
                return NotFound();

            product.ProductName = request.ProductName.Trim();
            product.ProductCategory = request.ProductCategory;
            product.Location = request.Location;
            product.TypeOfMeasurement = request.TypeOfMeasurement;
            product.Quantity = request.Quantity;
            product.BasePrice = request.BasePrice;
            product.CurrentPrice = request.CurrentPrice;
            product.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            return Ok(new ProductDTO
            {
                ProductId = product.ProductId,
                OwnerId = product.OwnerId,
                ProductName = product.ProductName,
                ProductCategory = product.ProductCategory,
                Location = product.Location,
                TypeOfMeasurement = product.TypeOfMeasurement,
                Quantity = product.Quantity,
                BasePrice = product.BasePrice,
                CurrentPrice = product.CurrentPrice,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            });
        }

        // DELETE: api/stocks/5
           
        [HttpDelete("DeleteStock/{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            if (FarmerId == null)
                return Unauthorized();

            var product = await _context.Products.FirstOrDefaultAsync(
                p => p.ProductId == id && p.OwnerId == FarmerId
            );

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

   
}