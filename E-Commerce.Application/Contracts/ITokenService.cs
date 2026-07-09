namespace E_Commerce.Application.Contracts;

public interface ITokenService
{
    // Takes only primitive user data (not ApplicationUser) so the Application
    // layer never needs to reference the Identity types living in Persistence.
    string CreateToken(string userId, string email, string displayName);
}
