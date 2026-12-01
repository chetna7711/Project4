namespace MemberApi.Services;

public interface IHashingService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    string HashSecurityAnswer(string answer);
    bool VerifySecurityAnswer(string answer, string hash);
}
