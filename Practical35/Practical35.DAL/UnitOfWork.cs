namespace Practical35.DAL;

public class UnitOfWork : IUnitOfWork
{
    private readonly List<Student> _students = [];

    public IRepository<Student> Students => new StudentRepository(_students);

    public async Task<int> SaveChangesAsync()
    {
        return await Task.FromResult(0);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}