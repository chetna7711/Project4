namespace MemberApi.Entities;

public class Education
{
    public int EducationId { get; set; }
    public int MemberId { get; set; }
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public short YearOfPassing { get; set; }
    public string Grade { get; set; } = string.Empty;

    public Member Member { get; set; } = null!;
}
