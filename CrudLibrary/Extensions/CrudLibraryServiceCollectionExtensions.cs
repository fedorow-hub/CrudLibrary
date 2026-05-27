using CrudLibrary.Querying;
using CrudLibrary.Services;
using CrudLibrary.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CrudLibrary.Extensions;

public static class CrudLibraryServiceCollectionExtensions
{
    public static IServiceCollection AddCrudLibrary(this IServiceCollection services)
    {
        services.TryAddScoped(typeof(ICrudService<,,,,>), typeof(CrudService<,,,,,>));
        services.TryAddSingleton(typeof(ICrudValidator<>), typeof(DataAnnotationsCrudValidator<>));
        services.TryAddSingleton(typeof(ICrudQueryAdapter<,>), typeof(DefaultCrudQueryAdapter<,>));

        return services;
    }
}
