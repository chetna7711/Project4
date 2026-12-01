using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class EducationDtoValidator : AbstractValidator<EducationDto>
{
    public EducationDtoValidator()
    {
        RuleFor(x => x.Degree)
            .NotEmpty().WithMessage("Degree is required")
            .MaximumLength(100).WithMessage("Degree must not exceed 100 characters");

        RuleFor(x => x.Institution)
            .NotEmpty().WithMessage("Institution is required")
            .MaximumLength(150).WithMessage("Institution must not exceed 150 characters");

        RuleFor(x => x.YearOfPassing)
            .GreaterThan((short)0).WithMessage("Year of passing is required");

        RuleFor(x => x.Grade)
            .NotEmpty().WithMessage("Grade is required")
            .MaximumLength(20).WithMessage("Grade must not exceed 20 characters");
    }
}
