using System.ComponentModel.DataAnnotations;

namespace CrudLibrary.Contracts.Paging;

public sealed class PagedRequest
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 500)]
    public int PageSize { get; set; } = 20;

    public string? SearchTerm { get; set; }

    public string? SortBy { get; set; }

    public SortDirection SortDirection { get; set; } = SortDirection.Asc;
}
