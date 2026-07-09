using E_Commerce.Persistence.Identity.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence.Identity;

// Separate DbContext from StoreDbContext on purpose: Identity owns its own
// schema (AspNetUsers, AspNetRoles, ...) and its own database, kept apart
// from the product/catalog data.
public class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Address> Addresses { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasOne(user => user.Address)
            .WithOne(address => address.AppUser)
            .HasForeignKey<Address>(address => address.UserId)
            .IsRequired(false);
    }
}
