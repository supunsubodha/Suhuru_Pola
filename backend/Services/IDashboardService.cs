using Backend.DTOs;

namespace Backend.Services;

public interface IDashboardService
{
    Task<FarmerSummaryDto> GetFarmerSummaryAsync(string userId);
    Task<BuyerSummaryDto> GetBuyerSummaryAsync(string userId);
}
