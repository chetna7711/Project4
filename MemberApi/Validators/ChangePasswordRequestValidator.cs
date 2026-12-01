using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public const string RequiredFieldsRuleSet = "RequiredFields";
    public const string PasswordRulesRuleSet = "PasswordRules";

    public ChangePasswordRequestValidator()
    {
        RuleSet(RequiredFieldsRuleSet, () =>
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required");
        });

        RuleSet(PasswordRulesRuleSet, () =>
        {
            RuleFor(x => x.NewPassword)
                .StrongPassword("New password")
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("New password must differ from the current password");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
        });
    }
}
