using System.Linq.Expressions;

namespace E_Commerce.Domain.Specifications;

// This is the contract for the Specification Pattern discussed in Session 3.
// It describes a query in a reusable object instead of hard-coding
// Where / Include / OrderBy calls inside the repository.
public interface ISpecification<T>
{
    // Where Condition -> Expression<Lambda Type> Criteria { get; }
    Expression<Func<T, bool>>? Criteria { get; }

    // List Of Includes -> ICollection<Expression<Lambda Type>> Includes { get; }
    List<Expression<Func<T, object>>> Includes { get; }

    // Sorting
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }

    // Pagination
    int Skip { get; }
    int Take { get; }
    bool IsPagingEnabled { get; }
}
