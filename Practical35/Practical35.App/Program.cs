IStudentService studentService = new StudentService(new UnitOfWork());

bool exit = false;
while (!exit)
{
    Console.WriteLine("=== Student Management Console ===");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View All Students");
    Console.WriteLine("3. View Student by ID");
    Console.WriteLine("4. Update Student Grade");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            await AddStudentAsync(studentService);
            break;
        case "2":
            await ViewAllStudentsAsync(studentService);
            break;
        case "3":
            await ViewStudentByIdAsync(studentService);
            break;
        case "4":
            await UpdateStudentGradeAsync(studentService);
            break;
        case "5":
            await DeleteStudentAsync(studentService);
            break;
        case "0":
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }

    Console.WriteLine();
}

static async Task AddStudentAsync(IStudentService service)
{
    Console.Write("Enter name: ");
    var name = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty. Please enter a valid name:");
        name = Console.ReadLine();
    }

    Console.Write("Enter email: ");
    var email = Console.ReadLine();
    while (!IsValidEmail(email!))
    {
        Console.WriteLine("Invalid email format. Please enter a valid email (e.g., user@domain.com):");
        email = Console.ReadLine();
    }

    Console.Write("Enter enrollment date (yyyy-MM-dd): ");
    var dateInput = Console.ReadLine();
    DateTime enrollmentDate;
    while (!DateTime.TryParse(dateInput, out enrollmentDate))
    {
        Console.WriteLine("Invalid date format. Please enter a valid date (yyyy-MM-dd):");
        dateInput = Console.ReadLine();
    }

    Console.Write("Enter grade: ");
    var grade = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(grade))
    {
        Console.WriteLine("Grade cannot be empty. Please enter a valid grade:");
        grade = Console.ReadLine();
    }

    var student = await service.AddStudentAsync(name!, email!, enrollmentDate, grade!);
    Console.WriteLine($"Student added with ID: {student.Id}");
}

static bool IsValidEmail(string email)
{
    var trimmedEmail = email.Trim();
    if (!Regex.IsMatch(trimmedEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        return false;

    return true;
}

static async Task ViewAllStudentsAsync(IStudentService service)
{
    var students = await service.GetAllStudentsAsync();
    if (!students.Any())
    {
        Console.WriteLine("No students found.");
        return;
    }

    Console.WriteLine("\n--- List of Students ---");
    foreach (var student in students)
    {
        Console.WriteLine($"ID: {student.Id}");
        Console.WriteLine($"Name: {student.Name}");
        Console.WriteLine($"Email: {student.Email}");
        Console.WriteLine($"Enrollment Date: {student.EnrollmentDate:yyyy-MM-dd}");
        Console.WriteLine($"Grade: {student.Grade}");
        Console.WriteLine($"Active: {student.IsActive}");
        Console.WriteLine();
    }
}

static async Task ViewStudentByIdAsync(IStudentService service)
{
    Console.Write("Enter student ID: ");
    var idInput = Console.ReadLine();
    if (!Guid.TryParse(idInput, out var id))
    {
        Console.WriteLine("Invalid ID format.");
        return;
    }

    var student = await service.GetStudentByIdAsync(id);
    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.WriteLine("\n--- Student Details ---");
    Console.WriteLine($"ID: {student.Id}");
    Console.WriteLine($"Name: {student.Name}");
    Console.WriteLine($"Email: {student.Email}");
    Console.WriteLine($"Enrollment Date: {student.EnrollmentDate:yyyy-MM-dd}");
    Console.WriteLine($"Grade: {student.Grade}");
    Console.WriteLine($"Active: {student.IsActive}");
}

static async Task UpdateStudentGradeAsync(IStudentService service)
{
    Console.Write("Enter student ID: ");
    var idInput = Console.ReadLine();
    if (!Guid.TryParse(idInput, out var id))
    {
        Console.WriteLine("Invalid ID format.");
        return;
    }

    var existingStudent = await service.GetStudentByIdAsync(id);
    if (existingStudent is null)
    {
        Console.WriteLine("Student not found with given ID.");
        return;
    }

    Console.Write("Enter new grade: ");
    var newGrade = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(newGrade))
    {
        Console.WriteLine("Grade cannot be empty. Please enter a valid grade:");
        newGrade = Console.ReadLine();
    }

    await service.UpdateStudentGradeAsync(id, newGrade);
    Console.WriteLine("Student grade updated successfully.");
}

static async Task DeleteStudentAsync(IStudentService service)
{
    Console.Write("Enter student ID: ");
    var idInput = Console.ReadLine();
    if (!Guid.TryParse(idInput, out var id))
    {
        Console.WriteLine("Invalid ID format.");
        return;
    }

    var existingStudent = await service.GetStudentByIdAsync(id);
    if (existingStudent is null)
    {
        Console.WriteLine("Student not found with given ID.");
        return;
    }

    await service.DeleteStudentAsync(id);
    Console.WriteLine("Student deleted successfully.");
}