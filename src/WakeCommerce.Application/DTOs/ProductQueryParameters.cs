namespace WakeCommerce.Application.DTOs;

public record ProductQueryParameters
{
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public string? Order { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
