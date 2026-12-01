namespace MemberApi.Dtos;

public interface IProfileDetails
{
    string FirstName { get; }
    string LastName { get; }
    DateOnly DateOfBirth { get; }
    string Phone { get; }
    AddressDto Address { get; }
    List<EducationDto> Education { get; }
    List<EmploymentDto> Employment { get; }
}
