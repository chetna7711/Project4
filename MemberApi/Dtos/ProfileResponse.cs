namespace MemberApi.Dtos;

public class ProfileResponse
{
    public int MemberId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = new();
    public List<EducationItemDto> Education { get; set; } = new();
    public List<EmploymentItemDto> Employment { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
