namespace EOP.Application.Common.Models;

public abstract class PaginationQuery
{
    private const int MaxPageSize = 100;

    public int PageNumber { get; init; } = 1;

    private int _pageSize = 20;

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value > MaxPageSize ? MaxPageSize : value < 1 ? 1 : value;
    }
}
