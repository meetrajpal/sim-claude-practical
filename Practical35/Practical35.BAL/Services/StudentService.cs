namespace Practical35.BAL.Services;

public class StudentService(IUnitOfWork unitOfWork) : IStudentService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Student> AddStudentAsync(string name, string email, DateTime enrollmentDate, string grade)
    {
        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            EnrollmentDate = enrollmentDate,
            Grade = grade,
            IsActive = true
        };

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.SaveChangesAsync();

        return student;
    }

    public async Task<IReadOnlyList<Student>> GetAllStudentsAsync()
    {
        return await _unitOfWork.Students.GetAllAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(Guid id)
    {
        return await _unitOfWork.Students.GetByIdAsync(id);
    }

    public async Task UpdateStudentGradeAsync(Guid id, string newGrade)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id);
        if (student is not null)
        {
            student.Grade = newGrade;
            await _unitOfWork.Students.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task DeleteStudentAsync(Guid id)
    {
        await _unitOfWork.Students.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}