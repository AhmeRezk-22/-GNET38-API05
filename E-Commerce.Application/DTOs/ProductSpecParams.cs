namespace E_Commerce.Application.DTOs;

// All the query-string options for GET /api/products come through here:
// filtering by brand/type, searching by name, sorting, and pagination.
public class ProductSpecParams
{
    private const int MaxPageSize = 50;

    // Filtering
    public int? BrandId { get; set; }
    public int? TypeId { get; set; }

    // Searching
    private string? _search;
    public string? Search
    {
        get => _search;
        set => _search = value?.Trim().ToLower();
    }

    // Sorting: "name" | "nameDesc" | "priceAsc" | "priceDesc"
    public string? Sort { get; set; }

    // Pagination
    public int PageIndex { get; set; } = 1;

    private int _pageSize = 6;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
