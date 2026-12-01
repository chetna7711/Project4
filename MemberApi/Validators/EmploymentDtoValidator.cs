using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class EmploymentDtoValidator : AbstractValidator<EmploymentDto>
{
    public EmploymentDtoValidator()
    {
        RuleFor(x => x.Company)
            .NotEmpty().WithMessage("Company is required")
            .MaximumLength(100).WithMessage("Company must not exceed 100 characters");

        RuleFor(x => x.Designation)
            .NotEmpty().WithMessage("Designation is required")
            .MaximumLength(100).WithMessage("Designation must not exceed 100 characters");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("End date must be on or after start date")
            .When(x => x.EndDate.HasValue);
    }
}
