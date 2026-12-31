namespace Backend.Services;

using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;

    public AdminService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserSummaryDto>> GetAllUsersAsync()
    {
        var UserSummary = await _context.Users
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Email = u.Email,
                UserName = u.UserName,
                IsVerified = u.IsVerified,
                Status = !u.LockoutEnabled || u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow
            })
            .ToListAsync();
        return UserSummary;
    }

    public async Task<UserSummaryDto?> GetUserByIdAsync(string id)
    {
        var user = await _context.Users
            .Where(u => u.Id == id)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Email = u.Email,
                UserName = u.UserName,
                IsVerified = u.IsVerified,
                Status = !u.LockoutEnabled || u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow
            })
            .FirstOrDefaultAsync();

        return user;
    }

    public async Task<UserSummaryDto?> GetUserByUserNameAsync(string username)
    {
        var user = await _context.Users
            .Where(u => u.UserName == username)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Email = u.Email,
                UserName = u.UserName,
                IsVerified = u.IsVerified,
                Status = !u.LockoutEnabled || u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow
            })
            .FirstOrDefaultAsync();

        return user;
    }

    // This will be implement later
    public async Task<List<UserSummaryDto>> GetUsersByRoleAsync(string role)
    {
        throw new NotImplementedException();
    }
    //This will be implement later
    public async Task<bool> CreateUserAsync(User user)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteUserAsync(string Id)
    {
        var user = await _context.Users.FindAsync(Id);
        if (user == null)
        {
            return false;
        }
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    //This will be implement later
    public async Task<bool> SuspendUserAsync(string Id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Complain>> GetComplainsAsync()
    {
        var complains = await _context.Complains
            .Where(c => c.IsResolved == false)
            .ToListAsync();
        return complains;
    }
    public async Task<bool> RemoveProductAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            return false;
        }
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}