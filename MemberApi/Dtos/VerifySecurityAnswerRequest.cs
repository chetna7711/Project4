namespace MemberApi.Dtos;

public class VerifySecurityAnswerRequest
{
    public string Email { get; set; } = string.Empty;
    public string SecurityAnswer { get; set; } = string.Empty;
}
