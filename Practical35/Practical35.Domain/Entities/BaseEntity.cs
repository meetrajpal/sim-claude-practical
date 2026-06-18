namespace Practical35.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; init; }
    public bool IsActive { get; set; } = true;
}