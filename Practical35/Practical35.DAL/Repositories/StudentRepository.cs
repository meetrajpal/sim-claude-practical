namespace Practical35.DAL.Repositories;

public class StudentRepository(List<Student> students) : BaseRepository<Student>(students), IRepository<Student>
{
}