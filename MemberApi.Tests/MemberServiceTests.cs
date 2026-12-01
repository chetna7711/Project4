using MemberApi.Dtos;
using MemberApi.Entities;
using MemberApi.Exceptions;
using MemberApi.Repositories;
using MemberApi.Services;
using MemberApi.Validators;
using Moq;

namespace MemberApi.Tests;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _memberRepositoryMock = new();
    private readonly HashingService _hashingService = new();
    private readonly RegisterRequestValidator _validator = new();
    private readonly UpdateProfileRequestValidator _updateProfileValidator = new();
    private readonly ChangePasswordRequestValidator _changePasswordValidator = new();

    private MemberService CreateService() =>
        new(_memberRepositoryMock.Object, _hashingService, _validator, _updateProfileValidator, _changePasswordValidator);

    private static RegisterRequest CreateValidRequest() => new()
    {
        FirstName = "John",
        LastName = "Doe",
        Email = "  John.Doe@Example.com ",
        Password = "Strong@123",
        ConfirmPassword = "Strong@123",
        DateOfBirth = new DateOnly(1999, 4, 15),
        Phone = "9876543210",
        Address = new AddressDto
        {
            AddressLine1 = "12 MG Road",
            AddressLine2 = "Near City Mall",
            City = "Raipur",
            State = "Chhattisgarh",
            PostalCode = "492001",
            Country = "India"
        },
        SecurityAnswer = "Goa",
        Education =
        [
            new EducationDto
            {
                Degree = "B.Tech",
                Institution = "ABC University",
                YearOfPassing = 2021,
                Grade = "8.2 CGPA"
            }
        ],
        Employment =
        [
            new EmploymentDto
            {
                Company = "XYZ Tech",
                Designation = "Trainee",
                StartDate = new DateOnly(2024, 7, 1),
                EndDate = null
            }
        ]
    };

    [Fact]
    public async Task RegisterAsync_ValidRequest_ReturnsRegisterResponse_AndHashesSecrets()
    {
        var request = CreateValidRequest();
        Member? savedMember = null;

        _memberRepositoryMock
            .Setup(r => r.EmailExistsAsync("john.doe@example.com"))
            .ReturnsAsync(false);

        _memberRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Member>()))
            .Callback<Member>(m => savedMember = m)
            .ReturnsAsync((Member m) =>
            {
                m.MemberId = 101;
                return m;
            });

        var result = await CreateService().RegisterAsync(request);

        Assert.Equal(101, result.MemberId);
        Assert.Equal("john.doe@example.com", result.Email);
        Assert.Equal("Registration successful", result.Message);

        Assert.NotNull(savedMember);
        Assert.NotEqual(request.Password, savedMember.PasswordHash);
        Assert.True(_hashingService.VerifyPassword(request.Password, savedMember.PasswordHash));
        Assert.NotEqual(request.SecurityAnswer, savedMember.SecurityAnswerHash);
        Assert.True(_hashingService.VerifySecurityAnswer(request.SecurityAnswer, savedMember.SecurityAnswerHash));
    }

    [Fact]
    public async Task RegisterAsync_MissingSecurityAnswer_ThrowsAppValidationException()
    {
        var request = CreateValidRequest();
        request.SecurityAnswer = "";

        var ex = await Assert.ThrowsAsync<AppValidationException>(
            () => CreateService().RegisterAsync(request));

        Assert.Equal("Validation failed", ex.Message);
        Assert.Contains(ex.Errors, e => e.Field == "securityAnswer");
    }

    [Fact]
    public async Task RegisterAsync_InvalidPostalCode_UsesCamelCaseNestedFieldName()
    {
        var request = CreateValidRequest();
        request.Address.PostalCode = "";

        var ex = await Assert.ThrowsAsync<AppValidationException>(
            () => CreateService().RegisterAsync(request));

        Assert.Contains(ex.Errors, e => e.Field == "address.postalCode");
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflictException()
    {
        var request = CreateValidRequest();

        _memberRepositoryMock
            .Setup(r => r.EmailExistsAsync("john.doe@example.com"))
            .ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => CreateService().RegisterAsync(request));

        Assert.Equal("Email is already registered", ex.Message);
        _memberRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task GetProfileAsync_ExistingMember_ReturnsMappedProfileWithoutSecrets()
    {
        var now = DateTime.UtcNow;
        var member = new Member
        {
            MemberId = 101,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PasswordHash = "secret-password-hash",
            SecurityAnswerHash = "secret-answer-hash",
            DateOfBirth = new DateOnly(1999, 4, 15),
            Phone = "9876543210",
            AddressLine1 = "12 MG Road",
            AddressLine2 = "Near City Mall",
            City = "Raipur",
            State = "Chhattisgarh",
            Country = "India",
            PostalCode = "492001",
            CreatedAt = now,
            UpdatedAt = now,
            Educations =
            [
                new Education
                {
                    EducationId = 1,
                    MemberId = 101,
                    Degree = "B.Tech",
                    Institution = "ABC University",
                    YearOfPassing = 2021,
                    Grade = "8.2 CGPA"
                }
            ],
            Employments =
            [
                new Employment
                {
                    EmploymentId = 2,
                    MemberId = 101,
                    Company = "XYZ Tech",
                    Designation = "Trainee",
                    StartDate = new DateOnly(2024, 7, 1),
                    EndDate = null
                }
            ]
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(101))
            .ReturnsAsync(member);

        var profile = await CreateService().GetProfileAsync(101);

        Assert.Equal(101, profile.MemberId);
        Assert.Equal("John", profile.FirstName);
        Assert.Equal("Doe", profile.LastName);
        Assert.Equal("john.doe@example.com", profile.Email);
        Assert.Equal("12 MG Road", profile.Address.AddressLine1);
        Assert.Single(profile.Education);
        Assert.Equal("B.Tech", profile.Education[0].Degree);
        Assert.Single(profile.Employment);
        Assert.Equal("XYZ Tech", profile.Employment[0].Company);

        var json = System.Text.Json.JsonSerializer.Serialize(profile);
        Assert.DoesNotContain("PasswordHash", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SecurityAnswerHash", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret-password-hash", json);
        Assert.DoesNotContain("secret-answer-hash", json);
    }

    [Fact]
    public async Task GetProfileAsync_MissingMember_ThrowsNotFoundException()
    {
        _memberRepositoryMock
            .Setup(r => r.GetByIdWithDetailsAsync(999))
            .ReturnsAsync((Member?)null);

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().GetProfileAsync(999));

        Assert.Equal("Member not found", ex.Message);
    }

    [Fact]
    public async Task UpdateProfileAsync_ValidRequest_UpdatesFieldsAndReplacesLists_WithoutChangingEmailOrHashes()
    {
        var originalCreatedAt = DateTime.UtcNow.AddDays(-5);
        var member = new Member
        {
            MemberId = 101,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PasswordHash = "original-password-hash",
            SecurityAnswerHash = "original-answer-hash",
            DateOfBirth = new DateOnly(1999, 4, 15),
            Phone = "9876543210",
            AddressLine1 = "12 MG Road",
            AddressLine2 = "Near City Mall",
            City = "Raipur",
            State = "Chhattisgarh",
            Country = "India",
            PostalCode = "492001",
            CreatedAt = originalCreatedAt,
            UpdatedAt = originalCreatedAt,
            Educations =
            [
                new Education { EducationId = 1, MemberId = 101, Degree = "Old Degree", Institution = "Old Univ", YearOfPassing = 2019, Grade = "7.0" }
            ],
            Employments =
            [
                new Employment { EmploymentId = 1, MemberId = 101, Company = "Old Co", Designation = "Intern", StartDate = new DateOnly(2022, 1, 1) }
            ]
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdForUpdateAsync(101))
            .ReturnsAsync(member);

        _memberRepositoryMock
            .Setup(r => r.SaveProfileUpdateAsync(member, It.IsAny<List<Education>>(), It.IsAny<List<Employment>>()))
            .Callback<Member, List<Education>, List<Employment>>((m, edus, emps) =>
            {
                m.Educations = edus;
                m.Employments = emps;
            })
            .Returns(Task.CompletedTask);

        var request = new UpdateProfileRequest
        {
            FirstName = "Johnny",
            LastName = "Smith",
            DateOfBirth = new DateOnly(1998, 5, 20),
            Phone = "9998887776",
            Address = new AddressDto
            {
                AddressLine1 = "45 Civil Lines",
                AddressLine2 = null,
                City = "Bilaspur",
                State = "Chhattisgarh",
                PostalCode = "495001",
                Country = "India"
            },
            Education =
            [
                new EducationDto { Degree = "M.Tech", Institution = "NIT", YearOfPassing = 2023, Grade = "9.0 CGPA" }
            ],
            Employment = []
        };

        var result = await CreateService().UpdateProfileAsync(101, request);

        Assert.Equal("Johnny", result.FirstName);
        Assert.Equal("Smith", result.LastName);
        Assert.Equal("45 Civil Lines", result.Address.AddressLine1);
        Assert.Null(result.Address.AddressLine2);
        Assert.Single(result.Education);
        Assert.Equal("M.Tech", result.Education[0].Degree);
        Assert.Empty(result.Employment);

        Assert.Equal("john.doe@example.com", member.Email);
        Assert.Equal("original-password-hash", member.PasswordHash);
        Assert.Equal("original-answer-hash", member.SecurityAnswerHash);
        Assert.True(member.UpdatedAt > originalCreatedAt);

        _memberRepositoryMock.Verify(
            r => r.SaveProfileUpdateAsync(member, It.IsAny<List<Education>>(), It.IsAny<List<Employment>>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_InvalidPostalCode_ThrowsAppValidationException()
    {
        var request = new UpdateProfileRequest
        {
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateOnly(1999, 4, 15),
            Phone = "9876543210",
            Address = new AddressDto
            {
                AddressLine1 = "45 Civil Lines",
                City = "Raipur",
                State = "Chhattisgarh",
                PostalCode = "12",
                Country = "India"
            }
        };

        var ex = await Assert.ThrowsAsync<AppValidationException>(
            () => CreateService().UpdateProfileAsync(101, request));

        Assert.Contains(ex.Errors, e => e.Field == "address.postalCode");
        _memberRepositoryMock.Verify(r => r.GetByIdForUpdateAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ValidRequest_UpdatesPasswordHashAndReturnsSuccess()
    {
        var member = new Member
        {
            MemberId = 101,
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };
        string? savedHash = null;

        _memberRepositoryMock
            .Setup(r => r.GetByIdAsync(101))
            .ReturnsAsync(member);

        _memberRepositoryMock
            .Setup(r => r.UpdatePasswordAsync(101, It.IsAny<string>(), It.IsAny<DateTime>()))
            .Callback<int, string, DateTime>((_, hash, _) => savedHash = hash)
            .Returns(Task.CompletedTask);

        var result = await CreateService().ChangePasswordAsync(101, new ChangePasswordRequest
        {
            CurrentPassword = "Strong@123",
            NewPassword = "NewStrong@456",
            ConfirmPassword = "NewStrong@456"
        });

        Assert.Equal("Password changed successfully", result.Message);
        Assert.NotNull(savedHash);
        Assert.NotEqual("NewStrong@456", savedHash);
        Assert.True(_hashingService.VerifyPassword("NewStrong@456", savedHash));
    }

    [Fact]
    public async Task ChangePasswordAsync_WrongCurrentPassword_ThrowsUnauthorizedException()
    {
        var member = new Member
        {
            MemberId = 101,
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdAsync(101))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            CreateService().ChangePasswordAsync(101, new ChangePasswordRequest
            {
                CurrentPassword = "Wrong@123",
                NewPassword = "NewStrong@456",
                ConfirmPassword = "NewStrong@456"
            }));

        Assert.Equal("Current password is incorrect", ex.Message);
    }

    [Fact]
    public async Task ChangePasswordAsync_SameAsCurrentPassword_ThrowsAppValidationException()
    {
        var member = new Member
        {
            MemberId = 101,
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdAsync(101))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().ChangePasswordAsync(101, new ChangePasswordRequest
            {
                CurrentPassword = "Strong@123",
                NewPassword = "Strong@123",
                ConfirmPassword = "Strong@123"
            }));

        Assert.Contains(ex.Errors, e =>
            e.Field == "newPassword" && e.Message == "New password must differ from the current password");
    }

    [Fact]
    public async Task ChangePasswordAsync_MismatchedPasswords_ThrowsAppValidationException()
    {
        var member = new Member
        {
            MemberId = 101,
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdAsync(101))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().ChangePasswordAsync(101, new ChangePasswordRequest
            {
                CurrentPassword = "Strong@123",
                NewPassword = "NewStrong@456",
                ConfirmPassword = "Different@456"
            }));

        Assert.Contains(ex.Errors, e => e.Field == "confirmPassword");
    }

    [Fact]
    public async Task ChangePasswordAsync_WeakPassword_ThrowsAppValidationException()
    {
        var member = new Member
        {
            MemberId = 101,
            PasswordHash = _hashingService.HashPassword("Strong@123")
        };

        _memberRepositoryMock
            .Setup(r => r.GetByIdAsync(101))
            .ReturnsAsync(member);

        var ex = await Assert.ThrowsAsync<AppValidationException>(() =>
            CreateService().ChangePasswordAsync(101, new ChangePasswordRequest
            {
                CurrentPassword = "Strong@123",
                NewPassword = "weak",
                ConfirmPassword = "weak"
            }));

        Assert.Contains(ex.Errors, e => e.Field == "newPassword");
    }
}
