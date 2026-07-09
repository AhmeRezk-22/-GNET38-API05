using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Contracts;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();

    // Specification-based reads: the repository no longer needs
    // if/else chains, it just evaluates whatever spec it's given.
    Task<T?> GetEntityWithSpecAsync(ISpecification<T> spec);
    Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec);
    Task<int> CountAsync(ISpecification<T> spec);
}
