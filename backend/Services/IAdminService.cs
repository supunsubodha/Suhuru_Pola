namespace Backend.Services;

using Backend.DTOs;
using Backend.Models;

public interface IAdminService
{
    Task<List<UserSummaryDto>> GetAllUsersAsync();
    Task<UserSummaryDto?> GetUserByIdAsync(string id);
    Task<UserSummaryDto?> GetUserByUserNameAsync(string username);
    Task<List<UserSummaryDto>> GetUsersByRoleAsync(string role);
    Task<bool> CreateUserAsync(User user);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> SuspendUserAsync(string id);
    Task<List<Complain>> GetComplainsAsync();
    Task<bool> RemoveProductAsync(int productId);
}
