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
    private readonly LoginRequestValidator _validator = new();

    private AuthService CreateService() =>
        new(_memberRepositoryMock.Object, _hashingService, _tokenServiceMock.Object, _validator);

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsLoginResponse()
    {
        var member = new Member
        {
            MemberId = 101,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

        var expiresAt = DateTime.UtcNow.AddMinutes(60);

        _memberRepositoryMock
            .Setup(r => r.GetByEmailAsync("john.doe@example.com"))
            .ReturnsAsync(member);

        _tokenServiceMock
            .Setup(t => t.CreateToken(member))
            .Returns(("jwt-token-value", expiresAt));

        var request = new LoginRequest
        {
            Email = "  John.Doe@Example.com ",
            Password = "Strong@123"
        };

        var result = await CreateService().LoginAsync(request);

        Assert.Equal("jwt-token-value", result.AccessToken);
        Assert.Equal("Bearer", result.TokenType);
        Assert.Equal(expiresAt, result.ExpiresAt);
        Assert.Equal("John Doe", result.MemberName);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorizedExceptionWithGenericMessage()
    {
        var member = new Member
        {
            MemberId = 101,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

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
}
