namespace MemberApi.Dtos;

public class RegisterRequest : IProfileDetails
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = new();
    public string SecurityAnswer { get; set; } = string.Empty;
    public List<EducationDto> Education { get; set; } = new();
    public List<EmploymentDto> Employment { get; set; } = new();
}
