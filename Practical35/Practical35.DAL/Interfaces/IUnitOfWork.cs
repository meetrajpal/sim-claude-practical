namespace Practical35.DAL.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Student> Students { get; }
    Task<int> SaveChangesAsync();
}