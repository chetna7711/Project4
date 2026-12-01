using MemberApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace MemberApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<Employment> Employments => Set<Employment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("Member");

            entity.HasKey(m => m.MemberId);
            entity.Property(m => m.MemberId).UseIdentityColumn();

            entity.Property(m => m.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.LastName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.Email)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(m => m.Email)
                .IsUnique()
                .HasDatabaseName("UX_Member_Email");

            entity.Property(m => m.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(m => m.DateOfBirth)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(m => m.Phone)
                .HasMaxLength(15)
                .IsRequired();

            entity.Property(m => m.AddressLine1)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(m => m.AddressLine2)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(m => m.City)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.State)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.Country)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.PostalCode)
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(m => m.SecurityAnswerHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(m => m.CreatedAt)
                .HasColumnType("datetime2")
                .IsRequired();

            entity.Property(m => m.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired();
        });

        modelBuilder.Entity<Education>(entity =>
        {
            entity.ToTable("Education");

            entity.HasKey(e => e.EducationId);
            entity.Property(e => e.EducationId).UseIdentityColumn();

            entity.Property(e => e.MemberId).IsRequired();

            entity.Property(e => e.Degree)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Institution)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.YearOfPassing)
                .IsRequired();

            entity.Property(e => e.Grade)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(e => e.MemberId)
                .HasDatabaseName("IX_Education_MemberId");

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Educations)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Employment>(entity =>
        {
            entity.ToTable("Employment");

            entity.HasKey(e => e.EmploymentId);
            entity.Property(e => e.EmploymentId).UseIdentityColumn();

            entity.Property(e => e.MemberId).IsRequired();

            entity.Property(e => e.Company)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Designation)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.StartDate)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(e => e.EndDate)
                .HasColumnType("date")
                .IsRequired(false);

            entity.HasIndex(e => e.MemberId)
                .HasDatabaseName("IX_Employment_MemberId");

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Employments)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
