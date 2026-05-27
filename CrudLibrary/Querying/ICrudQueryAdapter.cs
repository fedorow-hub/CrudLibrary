using CrudLibrary.Contracts.Paging;

namespace CrudLibrary.Querying;

public interface ICrudQueryAdapter<TEntity, in TFilter>
{
    IQueryable<TEntity> Apply(IQueryable<TEntity> query, PagedRequest request, TFilter? filter);
}
