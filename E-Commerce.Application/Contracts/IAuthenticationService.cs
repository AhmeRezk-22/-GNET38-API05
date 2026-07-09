using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;

public interface IAuthenticationService
{
    Task<UserDto?> LoginAsync(LoginDto loginDto);

    Task<UserDto?> RegisterAsync(RegisterDto registerDto);

    Task<bool> CheckEmailExistsAsync(string email);

    Task<UserDto?> GetCurrentUserAsync(string email);

    Task<AddressDto?> GetUserAddressAsync(string email);

    Task<AddressDto?> UpdateUserAddressAsync(string email, AddressDto addressDto);
}
