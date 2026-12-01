namespace MemberApi.Dtos;

public class EmploymentItemDto
{
    public int EmploymentId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
