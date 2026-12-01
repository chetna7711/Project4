namespace MemberApi.Dtos;

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string MemberName { get; set; } = string.Empty;
}
