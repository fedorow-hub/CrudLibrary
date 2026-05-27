namespace CrudLibrary.Exceptions;

public sealed class CrudConcurrencyException : Exception
{
    public CrudConcurrencyException(string message)
        : base(message)
    {
    }
}
