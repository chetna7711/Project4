using FluentValidation;
using FluentValidation.Results;
using MemberApi.Common;

namespace MemberApi.Validators;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        string fieldLabel = "Password")
    {
        return ruleBuilder
            .NotEmpty().WithMessage($"{fieldLabel} is required")
            .MinimumLength(8).WithMessage($"{fieldLabel} must be at least 8 characters")
            .Matches("[A-Z]").WithMessage($"{fieldLabel} must contain an upper case letter")
            .Matches("[a-z]").WithMessage($"{fieldLabel} must contain a lower case letter")
            .Matches("[0-9]").WithMessage($"{fieldLabel} must contain a digit")
            .Matches("[^a-zA-Z0-9]").WithMessage($"{fieldLabel} must contain a special character");
    }

    public static List<ErrorDetail> ToErrorDetails(this ValidationResult validationResult)
    {
        return validationResult.Errors
            .Select(error => new ErrorDetail
            {
                Field = ToCamelCasePath(error.PropertyName),
                Message = error.ErrorMessage
            })
            .ToList();
    }

    private static string ToCamelCasePath(string propertyPath)
    {
        if (string.IsNullOrWhiteSpace(propertyPath))
        {
            return string.Empty;
        }

        var parts = propertyPath.Split('.');
        for (var i = 0; i < parts.Length; i++)
        {
            var segment = parts[i];
            if (segment.Length > 0)
            {
                parts[i] = char.ToLowerInvariant(segment[0]) + segment[1..];
            }
        }

        return string.Join('.', parts);
    }
}
