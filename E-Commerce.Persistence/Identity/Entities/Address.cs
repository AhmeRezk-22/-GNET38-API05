namespace E_Commerce.Persistence.Identity.Entities;

// One-to-one with ApplicationUser, stored in its own table (see
// AppIdentityDbContext.OnModelCreating for the relationship configuration).
public class Address
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? AppUser { get; set; }
}
