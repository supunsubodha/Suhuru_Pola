namespace Backend.DTOs;

using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

public interface IAdminService
{
    Task<List<UserSummaryDto>> GetAllUsersAsync();
    Task<List<UserSummaryDto>> GetUserByIdAsync();
    Task<List<UserSummaryDto>> GetUsersByRole();
    Task<IActionResult> CreateUserAsync(User user);
    Task<IActionResult> DeleteUserAsync(string Id);
    Task<IActionResult> SuspendUserAsync(string Id);
    Task<Complain> GetComplainsAsync(Complain complain);
}