namespace CrudLibrary.Contracts.Errors;

public sealed class ApiError
{
    public required string Code { get; init; }

    public required string Message { get; init; }

    public IDictionary<string, string[]>? Errors { get; init; }
}
