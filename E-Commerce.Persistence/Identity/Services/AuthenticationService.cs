using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Persistence.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence.Identity.Services;

public class AuthenticationService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ITokenService tokenService) : IAuthenticationService
{
    public async Task<UserDto?> LoginAsync(LoginDto loginDto)
    {
        // Find user by email
        var user = await userManager.FindByEmailAsync(loginDto.Email);
        if (user is null) return null;

        // Verify the password
        var result = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: false);
        if (!result.Succeeded) return null;

        // Generate a JWT token and return the user information
        return MapToUserDto(user);
    }

    public async Task<UserDto?> RegisterAsync(RegisterDto registerDto)
    {
        if (await CheckEmailExistsAsync(registerDto.Email)) return null;

        // Create ApplicationUser
        var user = new ApplicationUser
        {
            Email = registerDto.Email,
            UserName = registerDto.Email,
            DisplayName = registerDto.DisplayName,
            PhoneNumber = registerDto.PhoneNumber
        };

        // Create the user in Identity
        var result = await userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded) return null;

        // Generate a JWT token and return the user information
        return MapToUserDto(user);
    }

    public Task<bool> CheckEmailExistsAsync(string email)
        => userManager.Users.AnyAsync(u => u.Email == email);

    public async Task<UserDto?> GetCurrentUserAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user is null ? null : MapToUserDto(user);
    }

    public async Task<AddressDto?> GetUserAddressAsync(string email)
    {
        var user = await userManager.Users
            .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Email == email);

        return user?.Address is null ? null : MapToAddressDto(user.Address);
    }

    public async Task<AddressDto?> UpdateUserAddressAsync(string email, AddressDto addressDto)
    {
        var user = await userManager.Users
            .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user is null) return null;

        if (user.Address is null)
        {
            user.Address = new Address { UserId = user.Id };
        }

        user.Address.FirstName = addressDto.FirstName;
        user.Address.LastName = addressDto.LastName;
        user.Address.Street = addressDto.Street;
        user.Address.City = addressDto.City;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded ? MapToAddressDto(user.Address) : null;
    }

    private UserDto MapToUserDto(ApplicationUser user) => new()
    {
        Email = user.Email!,
        DisplayName = user.DisplayName,
        Token = tokenService.CreateToken(user.Id, user.Email!, user.DisplayName)
    };

    private static AddressDto MapToAddressDto(Address address) => new()
    {
        FirstName = address.FirstName,
        LastName = address.LastName,
        Street = address.Street,
        City = address.City
    };
}
