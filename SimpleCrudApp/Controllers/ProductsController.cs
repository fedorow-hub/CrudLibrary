using CrudLibrary.Controllers;
using CrudLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using SimpleCrudApp.Features.Products;

namespace SimpleCrudApp.Controllers;

[Route("api/products")]
public sealed class ProductsController : CrudControllerBase<Guid, CreateProductDto, UpdateProductDto, ProductDto, ProductFilter>
{
    public ProductsController(
        ICrudService<Guid, CreateProductDto, UpdateProductDto, ProductDto, ProductFilter> service)
        : base(service)
    {
    }

    protected override object? GetEntityId(ProductDto dto) => dto.Id;
}
