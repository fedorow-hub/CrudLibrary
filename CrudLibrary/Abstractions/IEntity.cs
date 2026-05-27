namespace CrudLibrary.Abstractions;

public interface IEntity<TKey>
    where TKey : notnull
{
    TKey Id { get; set; }
}
