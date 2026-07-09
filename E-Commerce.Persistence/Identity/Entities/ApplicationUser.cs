using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Persistence.Identity.Entities;

// Lives in Persistence (not Domain) because it inherits from IdentityUser,
// which is an infrastructure-level type — Domain stays framework-agnostic.
public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    public Address? Address { get; set; }
}
