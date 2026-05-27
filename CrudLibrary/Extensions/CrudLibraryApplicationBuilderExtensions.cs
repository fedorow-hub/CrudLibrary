using CrudLibrary.Middleware;
using Microsoft.AspNetCore.Builder;

namespace CrudLibrary.Extensions;

public static class CrudLibraryApplicationBuilderExtensions
{
    public static IApplicationBuilder UseCrudExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<CrudExceptionHandlingMiddleware>();
    }
}
