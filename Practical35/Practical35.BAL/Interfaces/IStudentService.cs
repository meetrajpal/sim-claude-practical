namespace Practical35.BAL.Interfaces;

public interface IStudentService
{
    Task<Student> AddStudentAsync(string name, string email, DateTime enrollmentDate, string grade);
    Task<IReadOnlyList<Student>> GetAllStudentsAsync();
    Task<Student?> GetStudentByIdAsync(Guid id);
    Task UpdateStudentGradeAsync(Guid id, string newGrade);
    Task DeleteStudentAsync(Guid id);
}