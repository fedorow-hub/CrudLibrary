namespace CrudLibrary.Exceptions;

public sealed class CrudValidationException : Exception
{
    public CrudValidationException(IDictionary<string, string[]> errors)
        : base("Validation failed.")
    {
        Errors = errors;
    }

    public IDictionary<string, string[]> Errors { get; }
}
