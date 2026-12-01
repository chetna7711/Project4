namespace MemberApi.Dtos;

public class VerifySecurityAnswerResponse
{
    public bool Verified { get; set; }
    public string Message { get; set; } = string.Empty;
}
