namespace MemberApi.Services;

public class HashingService : IHashingService
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    public string HashSecurityAnswer(string answer)
    {
        var normalized = NormalizeSecurityAnswer(answer);
        return BCrypt.Net.BCrypt.HashPassword(normalized);
    }

    public bool VerifySecurityAnswer(string answer, string hash)
    {
        var normalized = NormalizeSecurityAnswer(answer);
        return BCrypt.Net.BCrypt.Verify(normalized, hash);
    }

    private static string NormalizeSecurityAnswer(string answer)
    {
        return (answer ?? string.Empty).Trim().ToLowerInvariant();
    }
}
