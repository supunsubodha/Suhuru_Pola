using Backend.DTOs;

namespace Backend.Services;

public interface IMarketplaceService
{
    Task<ServiceResult> PlaceBidAsync(string buyerId, PlaceBidDto model);
    Task<ServiceResult> GetInterestedBuyersAsync(string farmerId);

    Task<ServiceResult> GetProductsAsync();
    Task<ServiceResult> GetProductAsync(int id);
    Task<ServiceResult> GetMyBidsAsync(string buyerId);
}