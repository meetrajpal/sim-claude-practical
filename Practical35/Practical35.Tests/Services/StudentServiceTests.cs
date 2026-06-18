using Practical35.DAL.Interfaces; // for IUnitOfWork interface

namespace Practical35.Tests.Services;

public class StudentServiceTests
{
    private IUnitOfWork CreateUnitOfWork()
    {
        return new UnitOfWork();
    }

    [Fact]
    public async Task AddStudentAsync_Should_AddStudent_And_ReturnStudent()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        var name = "John Doe";
        var email = "john@example.com";
        var enrollmentDate = DateTime.Now;
        var grade = "A";

        // Act
        var result = await studentService.AddStudentAsync(name, email, enrollmentDate, grade);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(email, result.Email);
        Assert.Equal(enrollmentDate, result.EnrollmentDate);
        Assert.Equal(grade, result.Grade);
        Assert.True(result.IsActive);

        // Also verify that the student was added to the repository
        var allStudents = await unitOfWork.Students.GetAllAsync();
        Assert.Single(allStudents);
        Assert.Equal(result.Id, allStudents.First().Id);
    }

    [Fact]
    public async Task GetAllStudentsAsync_Should_ReturnAllStudents()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        await studentService.AddStudentAsync("Alice", "alice@example.com", DateTime.Now, "A");
        await studentService.AddStudentAsync("Bob", "bob@example.com", DateTime.Now, "B");

        // Act
        var result = await studentService.GetAllStudentsAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, s => s.Name == "Alice");
        Assert.Contains(result, s => s.Name == "Bob");
    }

    [Fact]
    public async Task GetStudentByIdAsync_WithExistingId_Should_ReturnStudent()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        var addedStudent = await studentService.AddStudentAsync("Charlie", "charlie@example.com", DateTime.Now, "C");
        var studentId = addedStudent.Id;

        // Act
        var result = await studentService.GetStudentByIdAsync(studentId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(studentId, result.Id);
        Assert.Equal("Charlie", result.Name);
    }

    [Fact]
    public async Task GetStudentByIdAsync_WithNonExistingId_Should_ReturnNull()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        var studentId = Guid.NewGuid();

        // Act
        var result = await studentService.GetStudentByIdAsync(studentId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateStudentGradeAsync_Should_UpdateGrade_And_SaveChanges()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        var addedStudent = await studentService.AddStudentAsync("David", "david@example.com", DateTime.Now, "B");
        var studentId = addedStudent.Id;

        // Act
        await studentService.UpdateStudentGradeAsync(studentId, "A");

        // Assert
        var updatedStudent = await unitOfWork.Students.GetByIdAsync(studentId);
        Assert.NotNull(updatedStudent);
        Assert.Equal("A", updatedStudent.Grade);
    }

    [Fact]
    public async Task DeleteStudentAsync_Should_DeleteStudent_And_SaveChanges()
    {
        // Arrange
        var unitOfWork = CreateUnitOfWork();
        var studentService = new StudentService(unitOfWork);
        var addedStudent = await studentService.AddStudentAsync("Eve", "eve@example.com", DateTime.Now, "C");
        var studentId = addedStudent.Id;

        // Act
        await studentService.DeleteStudentAsync(studentId);

        // Assert
        var deletedStudent = await unitOfWork.Students.GetByIdAsync(studentId);
        Assert.NotNull(deletedStudent); // Student should exist but be soft-deleted
        Assert.False(deletedStudent.IsActive); // Student should be marked as inactive
    }
}