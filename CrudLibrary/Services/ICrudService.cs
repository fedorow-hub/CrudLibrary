using CrudLibrary.Contracts.Paging;

namespace CrudLibrary.Services;

public interface ICrudService<TKey, in TCreateDto, in TUpdateDto, TReadDto, in TFilter>
    where TKey : notnull
{
    Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default);

    Task<TReadDto> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    Task<PagedResult<TReadDto>> ListAsync(PagedRequest request, TFilter? filter, CancellationToken cancellationToken = default);

    Task<TReadDto> UpdateAsync(TKey id, TUpdateDto dto, CancellationToken cancellationToken = default);

    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
}
