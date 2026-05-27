namespace SimpleCrudApp.Features.Products;

public sealed class ProductFilter
{
    public string? Category { get; init; }

    public bool? IsActive { get; init; }
}
