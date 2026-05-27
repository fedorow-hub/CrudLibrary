namespace CrudLibrary.Validation;

public interface ICrudValidator<in TModel>
{
    Task ValidateAndThrowAsync(TModel model, CancellationToken cancellationToken = default);
}
