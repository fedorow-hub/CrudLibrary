namespace CrudLibrary.Abstractions;

public interface IConcurrencyTracked
{
    byte[]? RowVersion { get; set; }
}
