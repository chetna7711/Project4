using FluentValidation;
using MemberApi.Dtos;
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

    public AuthService(
        IMemberRepository memberRepository,
        IHashingService hashingService,
        ITokenService tokenService,
        IValidator<LoginRequest> loginValidator)
    {
        _memberRepository = memberRepository;
        _hashingService = hashingService;
        _tokenService = tokenService;
        _loginValidator = loginValidator;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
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
}
