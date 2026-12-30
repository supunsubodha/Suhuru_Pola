using Backend.DTOs;

namespace Backend.Services;

public interface IMarketplaceService
{
    Task<ServiceResult> PlaceBidAsync(string buyerId, PlaceBidDto model);
    Task<ServiceResult> GetInterestedBuyersAsync(string farmerId);
}