using CrudLibrary.Extensions;
using CrudLibrary.Mapping;
using CrudLibrary.Services;
using Microsoft.EntityFrameworkCore;
using SimpleCrudApp.Data;
using SimpleCrudApp.Domain;
using SimpleCrudApp.Features.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCrudLibrary();
builder.Services.AddCrudEfCoreRepository<AppDbContext, Product, Guid>();
builder.Services.AddScoped<ICrudMapper<Product, CreateProductDto, UpdateProductDto, ProductDto>, ProductCrudMapper>();
builder.Services.AddScoped<ICrudService<Guid, CreateProductDto, UpdateProductDto, ProductDto, ProductFilter>,
    CrudService<Product, Guid, CreateProductDto, UpdateProductDto, ProductDto, ProductFilter>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseHttpsRedirection();
app.UseCrudExceptionHandling();
app.UseAuthorization();
app.MapControllers();
app.Run();
