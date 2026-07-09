namespace E_Commerce.Application.DTOs;

// Consistent API response wrapper for any list endpoint (Session 3: "Standard Response").
// Instead of returning a bare array, the client always gets paging info + the count
// of ALL matching elements (before Skip/Take) alongside the current page of data.
public class Pagination<T>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int Count { get; set; }
    public IReadOnlyList<T> Data { get; set; } = [];

    public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        Count = count;
        Data = data;
    }
}
