namespace MemberApi.Dtos;

public class EducationItemDto
{
    public int EducationId { get; set; }
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public short YearOfPassing { get; set; }
    public string Grade { get; set; } = string.Empty;
}
