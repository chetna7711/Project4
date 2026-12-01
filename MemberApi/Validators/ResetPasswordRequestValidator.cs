using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public const string RequiredFieldsRuleSet = "RequiredFields";
    public const string PasswordRulesRuleSet = "PasswordRules";

    public ResetPasswordRequestValidator()
    {
        RuleSet(RequiredFieldsRuleSet, () =>
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email must be a valid email address");

            RuleFor(x => x.SecurityAnswer)
                .NotEmpty().WithMessage("Security answer is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required");
        });

        RuleSet(PasswordRulesRuleSet, () =>
        {
            RuleFor(x => x.NewPassword)
                .StrongPassword("New password");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
        });
    }
}
