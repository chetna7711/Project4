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

    private MemberService CreateService() =>
        new(_memberRepositoryMock.Object, _hashingService, _validator);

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
}
