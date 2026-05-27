using CrudLibrary.Abstractions;
using CrudLibrary.Contracts.Common;
using CrudLibrary.Contracts.Paging;
using CrudLibrary.Exceptions;
using CrudLibrary.Mapping;
using CrudLibrary.Querying;
using CrudLibrary.Repositories;
using CrudLibrary.Validation;

namespace CrudLibrary.Services;

public sealed class CrudService<TEntity, TKey, TCreateDto, TUpdateDto, TReadDto, TFilter>
    : ICrudService<TKey, TCreateDto, TUpdateDto, TReadDto, TFilter>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull
{
    private readonly ICrudRepository<TEntity, TKey> _repository;
    private readonly ICrudMapper<TEntity, TCreateDto, TUpdateDto, TReadDto> _mapper;
    private readonly ICrudValidator<TCreateDto> _createValidator;
    private readonly ICrudValidator<TUpdateDto> _updateValidator;
    private readonly ICrudQueryAdapter<TEntity, TFilter> _queryAdapter;

    public CrudService(
        ICrudRepository<TEntity, TKey> repository,
        ICrudMapper<TEntity, TCreateDto, TUpdateDto, TReadDto> mapper,
        ICrudValidator<TCreateDto> createValidator,
        ICrudValidator<TUpdateDto> updateValidator,
        ICrudQueryAdapter<TEntity, TFilter> queryAdapter)
    {
        _repository = repository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _queryAdapter = queryAdapter;
    }

    public async Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var entity = _mapper.ToEntity(dto);
        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.ToReadDto(entity);
    }

    public async Task<TReadDto> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.FindByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new CrudNotFoundException($"Entity with id '{id}' was not found.");
        }

        return _mapper.ToReadDto(entity);
    }

    public async Task<PagedResult<TReadDto>> ListAsync(PagedRequest request, TFilter? filter, CancellationToken cancellationToken = default)
    {
        var query = _repository.Query(asNoTracking: true);
        query = _queryAdapter.Apply(query, request, filter);

        var total = await _repository.CountAsync(query, cancellationToken);
        var skip = (request.PageNumber - 1) * request.PageSize;
        var pageQuery = query.Skip(skip).Take(request.PageSize);
        var entities = await _repository.ToListAsync(pageQuery, cancellationToken);

        return new PagedResult<TReadDto>
        {
            Items = entities.Select(_mapper.ToReadDto).ToList(),
            TotalCount = total,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<TReadDto> UpdateAsync(TKey id, TUpdateDto dto, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var entity = await _repository.FindByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new CrudNotFoundException($"Entity with id '{id}' was not found.");
        }

        ValidateRowVersionIfNeeded(entity, dto);
        _mapper.ApplyUpdate(entity, dto);
        _repository.Update(entity);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.ToReadDto(entity);
    }

    public async Task DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.FindByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new CrudNotFoundException($"Entity with id '{id}' was not found.");
        }

        _repository.Remove(entity);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateRowVersionIfNeeded(TEntity entity, TUpdateDto dto)
    {
        if (entity is not IConcurrencyTracked trackedEntity || dto is not IHasRowVersion trackedDto)
        {
            return;
        }

        var incoming = trackedDto.RowVersion ?? [];
        var current = trackedEntity.RowVersion ?? [];
        if (!incoming.SequenceEqual(current))
        {
            throw new CrudConcurrencyException("The entity has been modified by another user.");
        }
    }
}
