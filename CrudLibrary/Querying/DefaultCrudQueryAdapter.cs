using System.Linq.Expressions;
using CrudLibrary.Contracts.Paging;

namespace CrudLibrary.Querying;

public sealed class DefaultCrudQueryAdapter<TEntity, TFilter> : ICrudQueryAdapter<TEntity, TFilter>
{
    public IQueryable<TEntity> Apply(IQueryable<TEntity> query, PagedRequest request, TFilter? filter)
    {
        query = ApplyExactFilters(query, filter);
        query = ApplySearch(query, request.SearchTerm);
        query = ApplySorting(query, request.SortBy, request.SortDirection);
        return query;
    }

    private static IQueryable<TEntity> ApplyExactFilters(IQueryable<TEntity> query, TFilter? filter)
    {
        if (filter is null)
        {
            return query;
        }

        var entityType = typeof(TEntity);
        var filterProperties = typeof(TFilter).GetProperties()
            .Where(p => p.CanRead);

        foreach (var filterProperty in filterProperties)
        {
            var filterValue = filterProperty.GetValue(filter);
            if (filterValue is null)
            {
                continue;
            }

            if (filterValue is string text && string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            var entityProperty = entityType.GetProperty(filterProperty.Name);
            if (entityProperty is null)
            {
                continue;
            }

            var parameter = Expression.Parameter(entityType, "e");
            var memberAccess = Expression.Property(parameter, entityProperty);
            var constant = Expression.Constant(filterValue, entityProperty.PropertyType);
            var comparison = Expression.Equal(memberAccess, constant);
            var predicate = Expression.Lambda<Func<TEntity, bool>>(comparison, parameter);
            query = query.Where(predicate);
        }

        return query;
    }

    private static IQueryable<TEntity> ApplySearch(IQueryable<TEntity> query, string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return query;
        }

        var entityType = typeof(TEntity);
        var stringProperties = entityType.GetProperties()
            .Where(p => p.PropertyType == typeof(string))
            .ToList();

        if (stringProperties.Count == 0)
        {
            return query;
        }

        var parameter = Expression.Parameter(entityType, "e");
        Expression? predicateBody = null;

        foreach (var property in stringProperties)
        {
            var memberAccess = Expression.Property(parameter, property);
            var notNull = Expression.NotEqual(memberAccess, Expression.Constant(null, typeof(string)));
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
            var containsCall = Expression.Call(memberAccess, containsMethod, Expression.Constant(searchTerm));
            var safeContains = Expression.AndAlso(notNull, containsCall);

            predicateBody = predicateBody is null
                ? safeContains
                : Expression.OrElse(predicateBody, safeContains);
        }

        var predicate = Expression.Lambda<Func<TEntity, bool>>(predicateBody!, parameter);
        return query.Where(predicate);
    }

    private static IQueryable<TEntity> ApplySorting(
        IQueryable<TEntity> query,
        string? sortBy,
        SortDirection sortDirection)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return query;
        }

        var entityType = typeof(TEntity);
        var property = entityType.GetProperty(sortBy);
        if (property is null)
        {
            return query;
        }

        var parameter = Expression.Parameter(entityType, "e");
        var memberAccess = Expression.Property(parameter, property);
        var keySelector = Expression.Lambda(memberAccess, parameter);
        var methodName = sortDirection == SortDirection.Desc ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);

        var ordered = Expression.Call(
            typeof(Queryable),
            methodName,
            [entityType, property.PropertyType],
            query.Expression,
            Expression.Quote(keySelector));

        return query.Provider.CreateQuery<TEntity>(ordered);
    }
}
