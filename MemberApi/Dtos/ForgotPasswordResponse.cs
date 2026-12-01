namespace MemberApi.Dtos;

public class ForgotPasswordResponse
{
    public string Email { get; set; } = string.Empty;
    public string SecurityQuestion { get; set; } = string.Empty;
}
