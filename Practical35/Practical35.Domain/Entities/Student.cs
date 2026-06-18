namespace Practical35.Domain.Entities;

public class Student : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime EnrollmentDate { get; set; }
    public string Grade { get; set; } = default!;
}