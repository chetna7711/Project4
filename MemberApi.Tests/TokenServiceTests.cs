using System.IdentityModel.Tokens.Jwt;
using MemberApi.Entities;
using MemberApi.Services;
using MemberApi.Settings;
using Microsoft.Extensions.Options;

namespace MemberApi.Tests;

public class TokenServiceTests
{
    private const string TestKey = "ThisIsASecureTestKeyWithAtLeast32Chars!";

    private static TokenService CreateTokenService(string key = TestKey, int expiryMinutes = 60)
    {
        var settings = Options.Create(new JwtSettings
        {
            Key = key,
            Issuer = "MemberApi",
            Audience = "MemberApiClients",
            ExpiryMinutes = expiryMinutes
        });

        return new TokenService(settings);
    }

    [Fact]
    public void CreateToken_IncludesRequiredClaims_AndExpiresInAbout60Minutes()
    {
        var tokenService = CreateTokenService();
        var member = new Member
        {
            MemberId = 101,
            Email = "john.doe@example.com"
        };

        var before = DateTime.UtcNow;
        var (tokenText, expiresAt) = tokenService.CreateToken(member);
        var after = DateTime.UtcNow;

        Assert.False(string.IsNullOrWhiteSpace(tokenText));

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenText);

        Assert.Equal("101", jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value);
        Assert.Equal("john.doe@example.com", jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value);

        var jti = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
        Assert.True(Guid.TryParse(jti, out var parsedJti) && parsedJti != Guid.Empty);

        Assert.NotNull(jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat));
        Assert.NotNull(jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp));
        Assert.Equal("MemberApi", jwt.Issuer);
        Assert.Contains("MemberApiClients", jwt.Audiences);

        Assert.InRange(expiresAt, before.AddMinutes(59), after.AddMinutes(61));
        Assert.InRange(jwt.ValidTo, before.AddMinutes(59), after.AddMinutes(61));
    }

    [Theory]
    [InlineData("")]
    [InlineData("too-short-key")]
    public void Constructor_ThrowsWhenKeyIsMissingOrTooShort(string invalidKey)
    {
        Assert.Throws<InvalidOperationException>(() => CreateTokenService(key: invalidKey));
    }
}
