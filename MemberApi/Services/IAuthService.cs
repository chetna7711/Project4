using MemberApi.Dtos;

namespace MemberApi.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<VerifySecurityAnswerResponse> VerifySecurityAnswerAsync(VerifySecurityAnswerRequest request);
    Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request);
}
