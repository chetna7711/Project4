using FluentValidation;
using MemberApi.Dtos;

namespace MemberApi.Validators;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        this.AddProfileRules();
    }
}
