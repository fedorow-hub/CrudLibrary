namespace CrudLibrary.Contracts.Common;

public interface IHasRowVersion
{
    byte[]? RowVersion { get; }
}
