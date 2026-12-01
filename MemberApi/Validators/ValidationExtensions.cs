using FluentValidation;
using FluentValidation.Results;
using MemberApi.Common;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public static class ValidationExtensions
{
    public static void AddProfileRules<T>(this AbstractValidator<T> validator)
        where T : IProfileDetails
    {
        validator.RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .Length(2, 50).WithMessage("First name must be between 2 and 50 characters");

        validator.RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .Length(2, 50).WithMessage("Last name must be between 2 and 50 characters");

        validator.RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required")
            .Must(dob => dob < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth must be in the past");

        validator.RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone is required")
            .Matches(@"^\d{10,15}$").WithMessage("Phone must be 10 to 15 digits");

        validator.RuleFor(x => x.Address)
            .NotNull().WithMessage("Address is required")
            .SetValidator(new AddressDtoValidator());

        validator.RuleForEach(x => x.Education)
            .SetValidator(new EducationDtoValidator())
            .When(x => x.Education is not null);

        validator.RuleForEach(x => x.Employment)
            .SetValidator(new EmploymentDtoValidator())
            .When(x => x.Employment is not null);
    }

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
