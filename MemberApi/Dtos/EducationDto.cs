namespace MemberApi.Dtos;

public class EducationDto
{
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public short YearOfPassing { get; set; }
    public string Grade { get; set; } = string.Empty;
}
