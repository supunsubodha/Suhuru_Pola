using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MarketplaceController : ControllerBase
{
    private readonly IMarketplaceService _service;

    public MarketplaceController(IMarketplaceService service)
    {
        _service = service;
    }

    [HttpPost("bid")]
    [Authorize(Roles = "Buyer")]
    public async Task<IActionResult> PlaceBid([FromBody] PlaceBidDto model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _service.PlaceBidAsync(userId, model);
        return StatusCode(result.Status, result.Body);
    }

    [HttpGet("interested-buyers")]
    public async Task<IActionResult> GetInterestedBuyers()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _service.GetInterestedBuyersAsync(userId);
        return StatusCode(result.Status, result.Body);
    }

        [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
    {
        var result = await _service.GetProductsAsync();
        return StatusCode(result.Status, result.Body);
    }

    [HttpGet("products/{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var result = await _service.GetProductAsync(id);
        return StatusCode(result.Status, result.Body);
    }

    [HttpGet("my-bids")]
    [Authorize(Roles = "Buyer")]
    public async Task<IActionResult> GetMyBids()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _service.GetMyBidsAsync(userId);
        return StatusCode(result.Status, result.Body);
    }
}