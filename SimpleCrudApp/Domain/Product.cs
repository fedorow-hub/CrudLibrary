using CrudLibrary.Abstractions;

namespace SimpleCrudApp.Domain;

public sealed class Product : IEntity<Guid>, IConcurrencyTracked
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int QuantityInStock { get; set; }

    public bool IsActive { get; set; } = true;

    public string Category { get; set; } = "General";

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public byte[]? RowVersion { get; set; }
}
