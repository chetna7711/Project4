using MemberApi.Dtos;

namespace MemberApi.Services;

public interface IMemberService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    Task<ProfileResponse> GetProfileAsync(int memberId);
    Task<ProfileResponse> UpdateProfileAsync(int memberId, UpdateProfileRequest request);
    Task<MessageResponse> ChangePasswordAsync(int memberId, ChangePasswordRequest request);
}
