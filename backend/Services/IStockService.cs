using Backend.DTOs;

namespace Backend.Services;

public interface IStockService
{
    Task<List<ProductDTO>> GetStocksAsync(string farmerId);
    Task AddStockAsync(string farmerId, ProductDTO request);
    Task<ProductDTO?> UpdateStockAsync(string farmerId, int productId, ProductDTO request);
    Task<bool> DeleteStockAsync(string farmerId, int productId);
}
