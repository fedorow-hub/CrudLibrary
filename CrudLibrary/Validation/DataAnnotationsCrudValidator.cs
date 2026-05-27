using System.ComponentModel.DataAnnotations;
using CrudLibrary.Exceptions;

namespace CrudLibrary.Validation;

public sealed class DataAnnotationsCrudValidator<TModel> : ICrudValidator<TModel>
{
    public Task ValidateAndThrowAsync(TModel model, CancellationToken cancellationToken = default)
    {
        var validationContext = new ValidationContext(model!);
        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model!, validationContext, validationResults, validateAllProperties: true);

        if (isValid)
        {
            return Task.CompletedTask;
        }

        var errors = validationResults
            .SelectMany(result =>
            {
                var members = result.MemberNames.Any() ? result.MemberNames : new[] { string.Empty };
                return members.Select(member => new { member, result.ErrorMessage });
            })
            .GroupBy(x => x.member)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(x => x.ErrorMessage ?? "Validation error.")
                    .Distinct()
                    .ToArray());

        throw new CrudValidationException(errors);
    }
}
