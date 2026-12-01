namespace MemberApi.Entities;

public class Employment
{
    public int EmploymentId { get; set; }
    public int MemberId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public Member Member { get; set; } = null!;
}
