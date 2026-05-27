namespace SimpleCrudApp.Features.Products;

public sealed class ProductDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public decimal Price { get; init; }

    public int QuantityInStock { get; init; }

    public bool IsActive { get; init; }

    public string Category { get; init; } = string.Empty;

    public DateTime CreatedAtUtc { get; init; }

    public DateTime UpdatedAtUtc { get; init; }

    public byte[]? RowVersion { get; init; }
}
