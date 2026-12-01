using FluentValidation;
using MemberApi.Dtos;
using MemberApi.Entities;
using MemberApi.Exceptions;
using MemberApi.Repositories;
using MemberApi.Validators;

namespace MemberApi.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IHashingService _hashingService;
    private readonly IValidator<RegisterRequest> _registerValidator;

    public MemberService(
        IMemberRepository memberRepository,
        IHashingService hashingService,
        IValidator<RegisterRequest> registerValidator)
    {
        _memberRepository = memberRepository;
        _hashingService = hashingService;
        _registerValidator = registerValidator;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var validationResult = await _registerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _memberRepository.EmailExistsAsync(normalizedEmail))
        {
            throw new ConflictException("Email is already registered");
        }

        var now = DateTime.UtcNow;
        var member = new Member
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _hashingService.HashPassword(request.Password),
            DateOfBirth = request.DateOfBirth,
            Phone = request.Phone.Trim(),
            AddressLine1 = request.Address.AddressLine1.Trim(),
            AddressLine2 = string.IsNullOrWhiteSpace(request.Address.AddressLine2)
                ? null
                : request.Address.AddressLine2.Trim(),
            City = request.Address.City.Trim(),
            State = request.Address.State.Trim(),
            Country = request.Address.Country.Trim(),
            PostalCode = request.Address.PostalCode.Trim(),
            SecurityAnswerHash = _hashingService.HashSecurityAnswer(request.SecurityAnswer),
            CreatedAt = now,
            UpdatedAt = now,
            Educations = (request.Education ?? [])
                .Select(e => new Education
                {
                    Degree = e.Degree.Trim(),
                    Institution = e.Institution.Trim(),
                    YearOfPassing = e.YearOfPassing,
                    Grade = e.Grade.Trim()
                })
                .ToList(),
            Employments = (request.Employment ?? [])
                .Select(e => new Employment
                {
                    Company = e.Company.Trim(),
                    Designation = e.Designation.Trim(),
                    StartDate = e.StartDate,
                    EndDate = e.EndDate
                })
                .ToList()
        };

        var created = await _memberRepository.AddAsync(member);

        return new RegisterResponse
        {
            MemberId = created.MemberId,
            Email = created.Email,
            Message = "Registration successful"
        };
    }

    public async Task<ProfileResponse> GetProfileAsync(int memberId)
    {
        var member = await _memberRepository.GetByIdWithDetailsAsync(memberId);
        if (member is null)
        {
            throw new NotFoundException("Member not found");
        }

        return MapToProfileResponse(member);
    }

    private static ProfileResponse MapToProfileResponse(Member member)
    {
        return new ProfileResponse
        {
            MemberId = member.MemberId,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            DateOfBirth = member.DateOfBirth,
            Phone = member.Phone,
            Address = new AddressDto
            {
                AddressLine1 = member.AddressLine1,
                AddressLine2 = member.AddressLine2,
                City = member.City,
                State = member.State,
                PostalCode = member.PostalCode,
                Country = member.Country
            },
            Education = member.Educations
                .Select(e => new EducationItemDto
                {
                    EducationId = e.EducationId,
                    Degree = e.Degree,
                    Institution = e.Institution,
                    YearOfPassing = e.YearOfPassing,
                    Grade = e.Grade
                })
                .ToList(),
            Employment = member.Employments
                .Select(e => new EmploymentItemDto
                {
                    EmploymentId = e.EmploymentId,
                    Company = e.Company,
                    Designation = e.Designation,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate
                })
                .ToList(),
            CreatedAt = member.CreatedAt,
            UpdatedAt = member.UpdatedAt
        };
    }
}
