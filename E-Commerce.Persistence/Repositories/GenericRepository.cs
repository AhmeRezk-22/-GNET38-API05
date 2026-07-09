using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Specifications;
using E_Commerce.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence.Repositories;

public class GenericRepository<T>(StoreDbContext dbContext) : IGenericRepository<T> where T : class
{
    public async Task<T?> GetByIdAsync(int id)
        => await dbContext.Set<T>().FindAsync(id);

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await dbContext.Set<T>().ToListAsync();

    // Instead of writing a new repository method for every combination of
    // filters/includes/sorting, we hand the spec to the SpecificationEvaluator
    // and run whatever IQueryable<T> it builds. This is the payoff of the
    // Specification Pattern from session 3.
    public async Task<T?> GetEntityWithSpecAsync(ISpecification<T> spec)
        => await ApplySpecification(spec).FirstOrDefaultAsync();

    public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec)
        => await ApplySpecification(spec).ToListAsync();

    public async Task<int> CountAsync(ISpecification<T> spec)
        => await ApplySpecification(spec).CountAsync();

    private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        => SpecificationEvaluator<T>.GetQuery(dbContext.Set<T>().AsQueryable(), spec);
}
