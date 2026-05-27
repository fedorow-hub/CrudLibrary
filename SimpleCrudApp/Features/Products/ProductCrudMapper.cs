using CrudLibrary.Mapping;
using SimpleCrudApp.Domain;

namespace SimpleCrudApp.Features.Products;

public sealed class ProductCrudMapper : ICrudMapper<Product, CreateProductDto, UpdateProductDto, ProductDto>
{
    public Product ToEntity(CreateProductDto dto)
    {
        var utcNow = DateTime.UtcNow;
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            QuantityInStock = dto.QuantityInStock,
            IsActive = dto.IsActive,
            Category = dto.Category.Trim(),
            CreatedAtUtc = utcNow,
            UpdatedAtUtc = utcNow
        };
    }

    public void ApplyUpdate(Product entity, UpdateProductDto dto)
    {
        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description?.Trim();
        entity.Price = dto.Price;
        entity.QuantityInStock = dto.QuantityInStock;
        entity.IsActive = dto.IsActive;
        entity.Category = dto.Category.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
    }

    public ProductDto ToReadDto(Product entity)
    {
        return new ProductDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            QuantityInStock = entity.QuantityInStock,
            IsActive = entity.IsActive,
            Category = entity.Category,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc,
            RowVersion = entity.RowVersion
        };
    }
}
