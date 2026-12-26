using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarketPlaceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MarketPlaceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/marketplace
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllAvailableProducts()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.Quantity > 0)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/marketplace/search?district=...&category=...&minPrice=...&maxPrice=...&query=...
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts(
            [FromQuery] string? district = null,
            [FromQuery] string? category = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string? query = null,
            [FromQuery] bool includeInactive = false)
        {
            var productsQuery = _context.Products
                .AsNoTracking()
                .AsQueryable();

            if (!includeInactive)
            {
                productsQuery = productsQuery.Where(p => p.IsActive && p.Quantity > 0);
            }

            if (!string.IsNullOrWhiteSpace(district))
            {
                var normalizedDistrict = district.Trim().ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Location.ToLower().Contains(normalizedDistrict));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var normalizedCategory = category.Trim().ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.ProductCategory.ToLower() == normalizedCategory ||
                    p.ProductCategory.ToLower().Contains(normalizedCategory));
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                var normalizedQuery = query.Trim().ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.ProductName.ToLower().Contains(normalizedQuery) ||
                    p.ProductCategory.ToLower().Contains(normalizedQuery) ||
                    p.Location.ToLower().Contains(normalizedQuery));
            }

            // Uses CurrentPrice when > 0, falling back to BasePrice
            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p =>
                    (p.CurrentPrice > 0 ? p.CurrentPrice : p.BasePrice) >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(p =>
                    (p.CurrentPrice > 0 ? p.CurrentPrice : p.BasePrice) <= maxPrice.Value);
            }

            var results = await productsQuery
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/marketplace/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} was not found." });
            }

            return Ok(product);
        }
    }
}