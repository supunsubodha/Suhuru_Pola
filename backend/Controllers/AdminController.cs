namespace Backend.Controllers;

using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Models;

[ApiController]
[Route("api/[controller]")]

[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    public readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    [Authorize (Roles = "Admin")]
    public async Task<ActionResult<List<UserSummaryDto>>> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("users/{id}")]
    [Authorize (Roles = "Admin")]
    public async Task<ActionResult<UserSummaryDto>> GetUserById(string id)
    {
        var user = await _adminService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpGet("user/{role}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserSummaryDto>>> GetUsersByRole(string role)
    {
        return StatusCode(501, "Not Implemented");
    }

    [HttpPost("create-user")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateUser([FromBody] User user)
    {
        return StatusCode(501, "Not Implemented");
    }

    [HttpDelete("delete-user/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteUser(string id)
    {
        var result = await _adminService.DeleteUserAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost("suspend-user/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> SuspendUser(string id)
    {
        return StatusCode(501, "Not Implemented");
    }

    [HttpGet("complains")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<Complain>>> GetComplains()
    {
        var complains = await _adminService.GetComplainsAsync();
        return Ok(complains);
    }

    [HttpDelete("remove-product/{productId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> RemoveProduct(string productId)
    {
        var result = await _adminService.RemoveProductAsync(int.Parse(productId));
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

}
