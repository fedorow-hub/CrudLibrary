namespace CrudLibrary.Mapping;

public interface ICrudMapper<TEntity, in TCreateDto, in TUpdateDto, out TReadDto>
{
    TEntity ToEntity(TCreateDto dto);

    void ApplyUpdate(TEntity entity, TUpdateDto dto);

    TReadDto ToReadDto(TEntity entity);
}
