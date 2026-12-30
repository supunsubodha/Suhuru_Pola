using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize (Roles = "Farmer")]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StocksController(IStockService stockService)
        {
            _stockService = stockService;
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

            var products = await _stockService.GetStocksAsync(FarmerId);
            return Ok(products);
        }

        // POST: api/stocks/AddStock
        [HttpPost("AddStock")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> AddStock(ProductDTO request)
        {
            if (FarmerId == null)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(request.ProductName))
                return BadRequest("Product name is required.");

            await _stockService.AddStockAsync(FarmerId, request);
            return StatusCode(201);
        }

        // PUT: api/stocks/UpdateStock/{id}
        [HttpPut("UpdateStock/{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<ActionResult<ProductDTO>> UpdateStock(int id, ProductDTO request)
        {
            if (FarmerId == null)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(request.ProductName))
                return BadRequest("Product name is required.");

            var product = await _stockService.UpdateStockAsync(FarmerId, id, request);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // DELETE: api/stocks/DeleteStock/{id}
        [HttpDelete("DeleteStock/{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            if (FarmerId == null)
                return Unauthorized();

            var deleted = await _stockService.DeleteStockAsync(FarmerId, id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }

   
}