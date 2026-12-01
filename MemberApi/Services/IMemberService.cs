using MemberApi.Dtos;

namespace MemberApi.Services;

public interface IMemberService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
}
