namespace CrudLibrary.Exceptions;

public sealed class CrudNotFoundException : Exception
{
    public CrudNotFoundException(string message)
        : base(message)
    {
    }
}
