using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    
    public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }
    
    //Register a new user with a specific role (Farmer or Buyer)
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        var allowedRoles = new List<string> { "Farmer", "Buyer" };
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

    //Login a user with email, username or NIC and password
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Identifier) ??
                   await _userManager.FindByNameAsync(model.Identifier) ??
                   await _userManager.Users.FirstOrDefaultAsync(u => u.NIC == model.Identifier);

        if(user == null)
        {
            return Unauthorized(new{Message="Invalid credentials"});
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, isPersistent: false, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return StatusCode(StatusCodes.Status423Locked, new { Message = "Account locked due to multiple failed attempts. Try again later." });
        }
        if(!result.Succeeded)
        {
            return Unauthorized(new { Message = "Invalid credentials." });
        }

        return Ok(new{Message=$"User {user.UserName} logged in successfully"});
    }
    
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok(new{Message="User logged out successfully"});
    }
    
    [AllowAnonymous]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Ok(null);
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            user.Id,
            user.Email,
            user.UserName,
            user.PhoneNumber,
            user.NIC,
            user.IsVerified,
            Roles = roles
        });
    }
}