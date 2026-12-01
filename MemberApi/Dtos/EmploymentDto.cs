namespace MemberApi.Dtos;

public class EmploymentDto
{
    public string Company { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
