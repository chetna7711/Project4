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
    private readonly IValidator<UpdateProfileRequest> _updateProfileValidator;
    private readonly IValidator<ChangePasswordRequest> _changePasswordValidator;

    public MemberService(
        IMemberRepository memberRepository,
        IHashingService hashingService,
        IValidator<RegisterRequest> registerValidator,
        IValidator<UpdateProfileRequest> updateProfileValidator,
        IValidator<ChangePasswordRequest> changePasswordValidator)
    {
        _memberRepository = memberRepository;
        _hashingService = hashingService;
        _registerValidator = registerValidator;
        _updateProfileValidator = updateProfileValidator;
        _changePasswordValidator = changePasswordValidator;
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
            Email = normalizedEmail,
            PasswordHash = _hashingService.HashPassword(request.Password),
            SecurityAnswerHash = _hashingService.HashSecurityAnswer(request.SecurityAnswer),
            CreatedAt = now,
            UpdatedAt = now,
            Educations = MapEducations(request.Education),
            Employments = MapEmployments(request.Employment)
        };

        ApplyProfileDetails(member, request);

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

    public async Task<ProfileResponse> UpdateProfileAsync(int memberId, UpdateProfileRequest request)
    {
        var validationResult = await _updateProfileValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.ToErrorDetails());
        }

        var member = await _memberRepository.GetByIdForUpdateAsync(memberId);
        if (member is null)
        {
            throw new NotFoundException("Member not found");
        }

        ApplyProfileDetails(member, request);
        member.UpdatedAt = DateTime.UtcNow;

        var newEducations = MapEducations(request.Education);
        var newEmployments = MapEmployments(request.Employment);

        await _memberRepository.SaveProfileUpdateAsync(member, newEducations, newEmployments);

        return MapToProfileResponse(member);
    }

    public async Task<MessageResponse> ChangePasswordAsync(int memberId, ChangePasswordRequest request)
    {
        var requiredResult = await _changePasswordValidator.ValidateAsync(
            request,
            options => options.IncludeRuleSets(ChangePasswordRequestValidator.RequiredFieldsRuleSet));
        if (!requiredResult.IsValid)
        {
            throw new AppValidationException(requiredResult.ToErrorDetails());
        }

        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member is null)
        {
            throw new NotFoundException("Member not found");
        }

        if (!_hashingService.VerifyPassword(request.CurrentPassword, member.PasswordHash))
        {
            throw new UnauthorizedException("Current password is incorrect");
        }

        var passwordResult = await _changePasswordValidator.ValidateAsync(
            request,
            options => options.IncludeRuleSets(ChangePasswordRequestValidator.PasswordRulesRuleSet));
        if (!passwordResult.IsValid)
        {
            throw new AppValidationException(passwordResult.ToErrorDetails());
        }

        var newPasswordHash = _hashingService.HashPassword(request.NewPassword);
        await _memberRepository.UpdatePasswordAsync(member.MemberId, newPasswordHash, DateTime.UtcNow);

        return new MessageResponse
        {
            Message = "Password changed successfully"
        };
    }

    private static void ApplyProfileDetails(Member member, IProfileDetails source)
    {
        member.FirstName = source.FirstName.Trim();
        member.LastName = source.LastName.Trim();
        member.DateOfBirth = source.DateOfBirth;
        member.Phone = source.Phone.Trim();
        member.AddressLine1 = source.Address.AddressLine1.Trim();
        member.AddressLine2 = string.IsNullOrWhiteSpace(source.Address.AddressLine2)
            ? null
            : source.Address.AddressLine2.Trim();
        member.City = source.Address.City.Trim();
        member.State = source.Address.State.Trim();
        member.Country = source.Address.Country.Trim();
        member.PostalCode = source.Address.PostalCode.Trim();
    }

    private static List<Education> MapEducations(List<EducationDto>? items)
    {
        return (items ?? [])
            .Select(e => new Education
            {
                Degree = e.Degree.Trim(),
                Institution = e.Institution.Trim(),
                YearOfPassing = e.YearOfPassing,
                Grade = e.Grade.Trim()
            })
            .ToList();
    }

    private static List<Employment> MapEmployments(List<EmploymentDto>? items)
    {
        return (items ?? [])
            .Select(e => new Employment
            {
                Company = e.Company.Trim(),
                Designation = e.Designation.Trim(),
                StartDate = e.StartDate,
                EndDate = e.EndDate
            })
            .ToList();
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
