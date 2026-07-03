namespace EOP.Application.Administration.Common;

public sealed record PaginationRequest(int PageNumber = 1, int PageSize = 20)
{
    public int NormalizedPageNumber => PageNumber < 1 ? 1 : PageNumber;

    public int NormalizedPageSize => PageSize is < 1 or > 100 ? 20 : PageSize;
}
