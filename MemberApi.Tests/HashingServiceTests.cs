using MemberApi.Services;

namespace MemberApi.Tests;

public class HashingServiceTests
{
    private readonly HashingService _hashingService = new();

    [Fact]
    public void HashPassword_And_VerifyPassword_SucceedsForMatchingPassword_AndFailsForWrongPassword()
    {
        const string password = "Strong@123";

        var hash = _hashingService.HashPassword(password);

        Assert.NotEqual(password, hash);
        Assert.True(_hashingService.VerifyPassword(password, hash));
        Assert.False(_hashingService.VerifyPassword("Wrong@123", hash));
    }

    [Theory]
    [InlineData("  goa ")]
    [InlineData("GOA")]
    [InlineData("Goa")]
    public void HashSecurityAnswer_And_VerifySecurityAnswer_IgnoresCaseAndWhitespace(string candidateAnswer)
    {
        const string originalAnswer = "Goa";

        var hash = _hashingService.HashSecurityAnswer(originalAnswer);

        Assert.NotEqual(originalAnswer, hash);
        Assert.True(_hashingService.VerifySecurityAnswer(candidateAnswer, hash));
    }

    [Fact]
    public void VerifySecurityAnswer_FailsForDifferentAnswer()
    {
        var hash = _hashingService.HashSecurityAnswer("Goa");

        Assert.False(_hashingService.VerifySecurityAnswer("Delhi", hash));
    }
}
