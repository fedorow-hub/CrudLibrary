using System.ComponentModel.DataAnnotations;

namespace SimpleCrudApp.Features.Products;

public sealed class CreateProductDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; init; }

    [Range(0.01, 100000000)]
    public decimal Price { get; init; }

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; init; }

    public bool IsActive { get; init; } = true;

    [Required]
    [MaxLength(100)]
    public string Category { get; init; } = "General";
}
