using MemberApi.Common;
using MemberApi.Dtos;
using MemberApi.Entities;
using MemberApi.Exceptions;
using MemberApi.Repositories;
using MemberApi.Services;
using MemberApi.Validators;
using Moq;

namespace MemberApi.Tests;

public class AuthServiceTests
{
    private readonly Mock<IMemberRepository> _memberRepositoryMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly HashingService _hashingService = new();
    private readonly LoginRequestValidator _loginValidator = new();
    private readonly ForgotPasswordRequestValidator _forgotPasswordValidator = new();
    private readonly VerifySecurityAnswerRequestValidator _verifySecurityAnswerValidator = new();
    private readonly ResetPasswordRequestValidator _resetPasswordValidator = new();

    private AuthService CreateService() =>
        new(
            _memberRepositoryMock.Object,
            _hashingService,
            _tokenServiceMock.Object,
            _loginValidator,
            _forgotPasswordValidator,
            _verifySecurityAnswerValidator,
            _resetPasswordValidator);

    private Member CreateSampleMember() => new()
    {
        MemberId = 101,
        FirstName = "John",
        LastName = "Doe",
        Email = "john.doe@example.com",
        PasswordHash = _hashingService.HashPassword("Strong@123"),
        SecurityAnswerHash = _hashingService.HashSecurityAnswer("Goa")
    };

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsLoginResponse()
    {
        var member = CreateSampleMember();
        var expiresAt = DateTime.UtcNow.AddMinutes(60);

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        _tokenServiceMock
            .Setup(t => t.CreateToken(member))
            .Returns(("jwt-token-value", expiresAt));

        var result = await CreateService().LoginAsync(new LoginRequest
        {
            Email = "  John.Doe@Example.com ",
            Password = "Strong@123"
        });

        Assert.Equal("jwt-token-value", result.AccessToken);
        Assert.Equal("Bearer", result.TokenType);
        Assert.Equal(expiresAt, result.ExpiresAt);
        Assert.Equal("John Doe", result.MemberName);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorizedExceptionWithGenericMessage()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            CreateService().LoginAsync(new LoginRequest
            {
                Email = "john.doe@example.com",
                Password = "WrongPassword@1"
            }));

        Assert.Equal("Invalid email or password", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsUnauthorizedExceptionWithSameMessage()
    {
        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((Member?)null);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            CreateService().LoginAsync(new LoginRequest
            {
                Email = "unknown@example.com",
                Password = "Strong@123"
            }));

        Assert.Equal("Invalid email or password", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_MissingPassword_ThrowsAppValidationException()
    {
        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().LoginAsync(new LoginRequest
            {
                Email = "john.doe@example.com",
                Password = ""
            }));

        Assert.Equal("Validation failed", ex.Message);
        Assert.Contains(ex.Errors, e => e.Field == "password" && e.Message == "Password is required");
    }

    [Fact]
    public async Task ForgotPasswordAsync_RegisteredEmail_ReturnsSecurityQuestion()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var result = await CreateService().ForgotPasswordAsync(new ForgotPasswordRequest
        {
            Email = "john.doe@example.com"
        });

        Assert.Equal("john.doe@example.com", result.Email);
        Assert.Equal(SecurityConstants.SecurityQuestion, result.SecurityQuestion);
    }

    [Fact]
    public async Task ForgotPasswordAsync_UnknownEmail_ThrowsNotFoundException()
    {
        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((Member?)null);

        var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService().ForgotPasswordAsync(new ForgotPasswordRequest
            {
                Email = "unknown@example.com"
            }));

        Assert.Equal("No account found for this email", ex.Message);
    }

    [Theory]
    [InlineData("Goa")]
    [InlineData("  goa ")]
    [InlineData("GOA")]
    public async Task VerifySecurityAnswerAsync_ValidAnswerWithAnyCaseOrSpaces_ReturnsVerified(string answer)
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var result = await CreateService().VerifySecurityAnswerAsync(new VerifySecurityAnswerRequest
        {
            Email = "john.doe@example.com",
            SecurityAnswer = answer
        });

        Assert.True(result.Verified);
        Assert.Equal("Answer verified. You can now reset your password", result.Message);
    }

    [Fact]
    public async Task VerifySecurityAnswerAsync_WrongAnswer_ThrowsBadRequestException()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateService().VerifySecurityAnswerAsync(new VerifySecurityAnswerRequest
            {
                Email = "john.doe@example.com",
                SecurityAnswer = "Delhi"
            }));

        Assert.Equal("Security answer is incorrect", ex.Message);
    }

    [Fact]
    public async Task VerifySecurityAnswerAsync_UnknownEmail_ThrowsBadRequestException()
    {
        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((Member?)null);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateService().VerifySecurityAnswerAsync(new VerifySecurityAnswerRequest
            {
                Email = "unknown@example.com",
                SecurityAnswer = "Goa"
            }));

        Assert.Equal("Security answer is incorrect", ex.Message);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidRequestWithoutPriorVerify_UpdatesHashedPassword()
    {
        var member = CreateSampleMember();
        string? savedHash = null;

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        _memberRepositoryMock
            .Setup(r => r.UpdatePasswordAsync(member.MemberId, It.IsAny<string>(), It.IsAny<DateTime>()))
            .Callback<int, string, DateTime>((_, hash, _) => savedHash = hash)
            .Returns(Task.CompletedTask);

        var result = await CreateService().ResetPasswordAsync(new ResetPasswordRequest
        {
            Email = "john.doe@example.com",
            SecurityAnswer = "  gOa ",
            NewPassword = "NewStrong@456",
            ConfirmPassword = "NewStrong@456"
        });

        Assert.Equal("Password reset successful", result.Message);
        Assert.NotNull(savedHash);
        Assert.NotEqual("NewStrong@456", savedHash);
        Assert.True(_hashingService.VerifyPassword("NewStrong@456", savedHash));
    }

    [Fact]
    public async Task ResetPasswordAsync_WrongAnswer_ThrowsBadRequestException_AndDoesNotSave()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateService().ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "john.doe@example.com",
                SecurityAnswer = "Delhi",
                NewPassword = "NewStrong@456",
                ConfirmPassword = "NewStrong@456"
            }));

        Assert.Equal("Security answer is incorrect", ex.Message);
        _memberRepositoryMock.Verify(
            r => r.UpdatePasswordAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>()),
            Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_UnknownEmail_ThrowsBadRequestException()
    {
        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((Member?)null);

        var ex = await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateService().ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "unknown@example.com",
                SecurityAnswer = "Goa",
                NewPassword = "NewStrong@456",
                ConfirmPassword = "NewStrong@456"
            }));

        Assert.Equal("Security answer is incorrect", ex.Message);
    }

    [Fact]
    public async Task ResetPasswordAsync_WeakPassword_ThrowsAppValidationException()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "john.doe@example.com",
                SecurityAnswer = "Goa",
                NewPassword = "weak",
                ConfirmPassword = "weak"
            }));

        Assert.Equal("Validation failed", ex.Message);
        Assert.Contains(ex.Errors, e => e.Field == "newPassword");
    }

    [Fact]
    public async Task ResetPasswordAsync_MismatchedPasswords_ThrowsAppValidationException()
    {
        var member = CreateSampleMember();

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().ResetPasswordAsync(new ResetPasswordRequest
            {
                Email = "john.doe@example.com",
                SecurityAnswer = "Goa",
                NewPassword = "NewStrong@456",
                ConfirmPassword = "Different@456"
            }));

        Assert.Equal("Validation failed", ex.Message);
        Assert.Contains(ex.Errors, e => e.Field == "confirmPassword");
    }
}
