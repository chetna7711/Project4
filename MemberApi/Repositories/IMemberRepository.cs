using MemberApi.Entities;

namespace MemberApi.Repositories;

public interface IMemberRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<Member?> GetByEmailAsync(string email);
    Task<Member?> GetByIdWithDetailsAsync(int memberId);
    Task<Member> AddAsync(Member member);
    Task UpdatePasswordAsync(int memberId, string passwordHash, DateTime updatedAt);
}
