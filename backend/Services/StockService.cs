namespace Backend.Services;

using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class StockService : IStockService
{
    private readonly ApplicationDbContext _context;

    public StockService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDTO>> GetStocksAsync(string farmerId)
    {
        return await _context.Products
            .Where(product => product.OwnerId == farmerId)
            .OrderByDescending(product => product.CreatedAt)
            .Select(product => new ProductDTO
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
            })
            .ToListAsync();
    }

    public async Task AddStockAsync(string farmerId, ProductDTO request)
    {
        var product = new Product
        {
            OwnerId = farmerId,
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
    }

    public async Task<ProductDTO?> UpdateStockAsync(string farmerId, int productId, ProductDTO request)
    {
        var product = await _context.Products.FirstOrDefaultAsync(
            item => item.ProductId == productId && item.OwnerId == farmerId
        );

        if (product == null)
            return null;

        product.ProductName = request.ProductName.Trim();
        product.ProductCategory = request.ProductCategory;
        product.Location = request.Location;
        product.TypeOfMeasurement = request.TypeOfMeasurement;
        product.Quantity = request.Quantity;
        product.BasePrice = request.BasePrice;
        product.CurrentPrice = request.CurrentPrice;
        product.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return new ProductDTO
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
        };
    }

    public async Task<bool> DeleteStockAsync(string farmerId, int productId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(
            item => item.ProductId == productId && item.OwnerId == farmerId
        );

        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}
