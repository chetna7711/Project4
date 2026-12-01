using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class VerifySecurityAnswerRequestValidator : AbstractValidator<VerifySecurityAnswerRequest>
{
    public VerifySecurityAnswerRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address");

        RuleFor(x => x.SecurityAnswer)
            .NotEmpty().WithMessage("Security answer is required");
    }
}
