using Backend.DTOs;
namespace backend.Services;
public interface IDashboardService
{
    Task<FarmerSummaryDTO> GetFarmerSummary(string userId);
    Task<BuyerSummaryDTO> GetBuyerSummary(string userId);
}