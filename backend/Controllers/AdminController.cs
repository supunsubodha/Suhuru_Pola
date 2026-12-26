namespace Backend.Controllers;

using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Backend.Models;

[ApiController]
[Route("api/[controller]")]

[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    public readonly IAdminService _adminService;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(IAdminService adminService, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _adminService = adminService;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet("users")]
    [Authorize (Roles = "Admin")]
    public async Task<ActionResult<List<UserSummaryDto>>> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("users/{username}")]
    [Authorize (Roles = "Admin")]
    public async Task<ActionResult<UserSummaryDto>> GetUserByUserName(string username)
    {
        var user = await _adminService.GetUserByUserNameAsync(username);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpGet("users/id/{id}")]
    [Authorize(Roles = "Admin")]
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
    public async Task<ActionResult> CreateUser([FromBody] RegisterDto model)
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


    // Admins should be able to create other admins, but I don't know. This endpoint is feels like a bad idea because I have to manually alter the code to allow anonymous users to create very first admin, because there will be no admin at very first deployement. That's feels like security issue.
    [HttpPost("create-admin")]
    [Authorize(Roles = "Admin")]
    //[AllowAnonymous]
    public async Task<IActionResult> CreateAdmin([FromBody] RegisterDto model)
    {
        var allowedRoles = new List<string> { "Admin" };
        if (!allowedRoles.Contains(model.Role))
        {
            return BadRequest("Invalid role");
        }

        if (await _userManager.FindByEmailAsync(model.Email) != null)
        {
            return BadRequest("This Email is already exists");
        }
        if (await _userManager.FindByNameAsync(model.UserName) != null)
        {
            return BadRequest("This User Name is already exists");
        }
        if (await _userManager.Users.AnyAsync(u => u.NIC == model.NIC))
        {
            return BadRequest("This NIC is already exists");
        }

        var user = new User
        {
            Email = model.Email,
            UserName = model.UserName,
            NIC = model.NIC,
            PhoneNumber = model.PhoneNumber.ToString(),
            IsVerified = false
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }
        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            await _roleManager.CreateAsync(new IdentityRole(model.Role));
        }
        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            return BadRequest(roleResult.Errors);
        }

        return Ok(new { Message = $"User {model.UserName} registered successfully as {model.Role}" });
    }

}
