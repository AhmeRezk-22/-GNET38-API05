using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Domain.Specifications;

// Combines a specification's rules (Criteria, Includes, OrderBy, Paging)
// into a single IQueryable<T>. This is the "Evaluator" mentioned in the
// session 3 slides: "Combine them using Evaluator [Cleaner, maintainable code]".
public static class SpecificationEvaluator<T> where T : class
{
    public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
    {
        var query = inputQuery;

        // 2. Where Condition
        if (spec.Criteria is not null)
            query = query.Where(spec.Criteria);

        // Sorting
        if (spec.OrderBy is not null)
            query = query.OrderBy(spec.OrderBy);

        if (spec.OrderByDescending is not null)
            query = query.OrderByDescending(spec.OrderByDescending);

        // 3. List Of Includes
        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        // Pagination -> Skip / Take
        if (spec.IsPagingEnabled)
            query = query.Skip(spec.Skip).Take(spec.Take);

        return query;
    }
}
