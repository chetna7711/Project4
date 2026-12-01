using MemberApi.Data;
using MemberApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace MemberApi.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly AppDbContext _context;

    public MemberRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Members
            .AsNoTracking()
            .AnyAsync(m => m.Email == email);
    }

    public async Task<Member?> GetByEmailAsync(string email)
    {
        return await _context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Email == email);
    }

    public async Task<Member?> GetByIdAsync(int memberId)
    {
        return await _context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MemberId == memberId);
    }

    public async Task<Member?> GetByIdWithDetailsAsync(int memberId)
    {
        return await _context.Members
            .AsNoTracking()
            .Include(m => m.Educations)
            .Include(m => m.Employments)
            .FirstOrDefaultAsync(m => m.MemberId == memberId);
    }

    public async Task<Member?> GetByIdForUpdateAsync(int memberId)
    {
        return await _context.Members
            .Include(m => m.Educations)
            .Include(m => m.Employments)
            .FirstOrDefaultAsync(m => m.MemberId == memberId);
    }

    public async Task<Member> AddAsync(Member member)
    {
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task SaveProfileUpdateAsync(
        Member member,
        List<Education> newEducations,
        List<Employment> newEmployments)
    {
        _context.Educations.RemoveRange(member.Educations);
        _context.Employments.RemoveRange(member.Employments);

        member.Educations = newEducations;
        member.Employments = newEmployments;

        await _context.SaveChangesAsync();
    }

    public async Task UpdatePasswordAsync(int memberId, string passwordHash, DateTime updatedAt)
    {
        var member = await _context.Members.FirstOrDefaultAsync(m => m.MemberId == memberId);
        if (member is null)
        {
            return;
        }

        member.PasswordHash = passwordHash;
        member.UpdatedAt = updatedAt;
        await _context.SaveChangesAsync();
    }
}
