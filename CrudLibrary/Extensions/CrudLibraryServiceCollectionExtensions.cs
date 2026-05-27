using CrudLibrary.Querying;
using CrudLibrary.Repositories;
using CrudLibrary.Services;
using CrudLibrary.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CrudLibrary.Extensions;

public static class CrudLibraryServiceCollectionExtensions
{
    public static IServiceCollection AddCrudLibrary(this IServiceCollection services)
    {
        services.TryAddSingleton(typeof(ICrudValidator<>), typeof(DataAnnotationsCrudValidator<>));
        services.TryAddSingleton(typeof(ICrudQueryAdapter<,>), typeof(DefaultCrudQueryAdapter<,>));

        return services;
    }

    public static IServiceCollection AddCrudEfCoreRepository<TDbContext, TEntity, TKey>(this IServiceCollection services)
        where TDbContext : DbContext
        where TEntity : class
        where TKey : notnull
    {
        services.TryAddScoped<ICrudRepository<TEntity, TKey>, EfCoreCrudRepository<TEntity, TKey, TDbContext>>();
        return services;
    }
}
