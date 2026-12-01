using MemberApi.Entities;

namespace MemberApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(Member member);
}
