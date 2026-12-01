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

    public async Task<Member> AddAsync(Member member)
    {
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }
}
