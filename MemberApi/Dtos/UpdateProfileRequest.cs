namespace MemberApi.Dtos;

public class UpdateProfileRequest : IProfileDetails
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = new();
    public List<EducationDto> Education { get; set; } = new();
    public List<EmploymentDto> Employment { get; set; } = new();
}
