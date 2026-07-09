using System.Security.Claims;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(IAuthenticationService authenticationService) : ControllerBase
{
    // POST /api/Authentication/Login
    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await authenticationService.LoginAsync(loginDto);
        return user is null ? Unauthorized("Invalid email or password.") : Ok(user);
    }

    // POST /api/Authentication/Register
    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var user = await authenticationService.RegisterAsync(registerDto);
        return user is null ? BadRequest("Email is already registered.") : Ok(user);
    }

    // GET /api/Authentication/emailexists?email=someone@example.com
    [HttpGet("emailexists")]
    public async Task<IActionResult> CheckEmailExists([FromQuery] string email)
        => Ok(await authenticationService.CheckEmailExistsAsync(email));

    // GET /api/Authentication/CurrentUser
    [Authorize]
    [HttpGet("CurrentUser")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var user = await authenticationService.GetCurrentUserAsync(email);
        return user is null ? Unauthorized() : Ok(user);
    }

    // GET /api/Authentication/Address
    [Authorize]
    [HttpGet("Address")]
    public async Task<IActionResult> GetAddress()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var address = await authenticationService.GetUserAddressAsync(email);
        return Ok(address ?? new AddressDto());
    }

    // PUT /api/Authentication/Address
    [Authorize]
    [HttpPut("Address")]
    public async Task<IActionResult> UpdateAddress(AddressDto addressDto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var updatedAddress = await authenticationService.UpdateUserAddressAsync(email, addressDto);
        return updatedAddress is null ? BadRequest("Could not update the address.") : Ok(updatedAddress);
    }
}
