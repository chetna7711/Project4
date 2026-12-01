using FluentValidation;
using MemberApi.Common;
using MemberApi.Dtos;
using MemberApi.Entities;
using MemberApi.Exceptions;
using MemberApi.Repositories;
using MemberApi.Validators;

namespace MemberApi.Services;

public class AuthService : IAuthService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IHashingService _hashingService;
    private readonly ITokenService _tokenService;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<ForgotPasswordRequest> _forgotPasswordValidator;
    private readonly IValidator<VerifySecurityAnswerRequest> _verifySecurityAnswerValidator;
    private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;

    public AuthService(
        IMemberRepository memberRepository,
        IHashingService hashingService,
        ITokenService tokenService,
        IValidator<LoginRequest> loginValidator,
        IValidator<ForgotPasswordRequest> forgotPasswordValidator,
        IValidator<VerifySecurityAnswerRequest> verifySecurityAnswerValidator,
        IValidator<ResetPasswordRequest> resetPasswordValidator)
    {
        _memberRepository = memberRepository;
        _hashingService = hashingService;
        _tokenService = tokenService;
        _loginValidator = loginValidator;
        _forgotPasswordValidator = forgotPasswordValidator;
        _verifySecurityAnswerValidator = verifySecurityAnswerValidator;
        _resetPasswordValidator = resetPasswordValidator;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var member = await _memberRepository.GetByEmailAsync(normalizedEmail);

        if (member is null || !_hashingService.VerifyPassword(request.Password, member.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password");
        }

        var (token, expiresAt) = _tokenService.CreateToken(member);

        return new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
            MemberName = $"{member.FirstName} {member.LastName}"
        };
    }

    public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var validationResult = await _forgotPasswordValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var member = await _memberRepository.GetByEmailAsync(normalizedEmail);

        if (member is null)
        {
            throw new NotFoundException("No account found for this email");
        }

        return new ForgotPasswordResponse
        {
            Email = member.Email,
            SecurityQuestion = SecurityConstants.SecurityQuestion
        };
    }

    public async Task<VerifySecurityAnswerResponse> VerifySecurityAnswerAsync(VerifySecurityAnswerRequest request)
    {
        var validationResult = await _verifySecurityAnswerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        await VerifyMemberSecurityAnswerAsync(request.Email, request.SecurityAnswer);

        return new VerifySecurityAnswerResponse
        {
            Verified = true,
            Message = "Answer verified. You can now reset your password"
        };
    }

    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var requiredResult = await _resetPasswordValidator.ValidateAsync(
            request,
            options => options.IncludeRuleSets(ResetPasswordRequestValidator.RequiredFieldsRuleSet));
        if (!requiredResult.IsValid)
        {
            throw new AppValidationException(requiredResult.ToErrorDetails());
        }

        var member = await VerifyMemberSecurityAnswerAsync(request.Email, request.SecurityAnswer);

        var passwordResult = await _resetPasswordValidator.ValidateAsync(
            request,
            options => options.IncludeRuleSets(ResetPasswordRequestValidator.PasswordRulesRuleSet));
        if (!passwordResult.IsValid)
        {
            throw new AppValidationException(passwordResult.ToErrorDetails());
        }

        var newPasswordHash = _hashingService.HashPassword(request.NewPassword);
        await _memberRepository.UpdatePasswordAsync(member.MemberId, newPasswordHash, DateTime.UtcNow);

        return new MessageResponse
        {
            Message = "Password reset successful"
        };
    }

    private async Task<Member> VerifyMemberSecurityAnswerAsync(string email, string securityAnswer)
    {
        var normalizedEmail = NormalizeEmail(email);
        var member = await _memberRepository.GetByEmailAsync(normalizedEmail);

        if (member is null || !_hashingService.VerifySecurityAnswer(securityAnswer, member.SecurityAnswerHash))
        {
            throw new BadRequestException("Security answer is incorrect");
        }

        return member;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
