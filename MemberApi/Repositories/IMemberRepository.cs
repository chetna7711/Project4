using MemberApi.Entities;

namespace MemberApi.Repositories;

public interface IMemberRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<Member?> GetByEmailAsync(string email);
    Task<Member?> GetByIdAsync(int memberId);
    Task<Member?> GetByIdWithDetailsAsync(int memberId);
    Task<Member?> GetByIdForUpdateAsync(int memberId);
    Task<Member> AddAsync(Member member);
    Task SaveProfileUpdateAsync(Member member, List<Education> newEducations, List<Employment> newEmployments);
    Task UpdatePasswordAsync(int memberId, string passwordHash, DateTime updatedAt);
}
