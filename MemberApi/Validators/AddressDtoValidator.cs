using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.AddressLine1)
            .NotEmpty().WithMessage("Address line 1 is required")
            .Length(5, 100).WithMessage("Address line 1 must be between 5 and 100 characters");

        RuleFor(x => x.AddressLine2)
            .MaximumLength(100).WithMessage("Address line 2 must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.AddressLine2));

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .Length(2, 50).WithMessage("City must be between 2 and 50 characters");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required")
            .Length(2, 50).WithMessage("State must be between 2 and 50 characters");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Postal code is required")
            .Matches("^[a-zA-Z0-9]{4,10}$").WithMessage("Postal code must be 4 to 10 letters or digits");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .Length(2, 50).WithMessage("Country must be between 2 and 50 characters");
    }
}
