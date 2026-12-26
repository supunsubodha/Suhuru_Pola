namespace Backend.Controllers;

using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class  DashboardController : ControllerBase
{
    public readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("farmer-summary")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<FarmerSummaryDto>> GetFarmerSummary()
    {
        var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(farmerId))
        {
            return Unauthorized("User Id claim is missing. ");
        }
        var summary = await _dashboardService.GetFarmerSummaryAsync(farmerId);
        return Ok(summary);
    }

    [HttpGet("buyer-summary")]
    [Authorize(Roles = "Buyer")]
    public async Task<ActionResult<BuyerSummaryDto>> GetBuyerSummary()
    {
        var buyerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(buyerId))
        {
            return Unauthorized("User Id claim is missing. ");
        }
        var summary = await _dashboardService.GetBuyerSummaryAsync(buyerId);
        return Ok(summary);
    }

}