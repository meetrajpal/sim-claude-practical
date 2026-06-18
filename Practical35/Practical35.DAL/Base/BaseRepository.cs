namespace Practical35.DAL.Base;

public abstract class BaseRepository<T>(List<T> items) : IRepository<T> where T : BaseEntity
{
    protected readonly List<T> _items = items;

    public virtual Task<T?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_items.FirstOrDefault(i => i.Id == id));
    }

    public virtual Task<IReadOnlyList<T>> GetAllAsync()
    {
        return Task.FromResult((IReadOnlyList<T>)_items);
    }

    public virtual Task AddAsync(T entity)
    {
        _items.Add(entity);
        return Task.CompletedTask;
    }

    public virtual Task UpdateAsync(T entity)
    {
        int index = -1;
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == entity.Id)
            {
                index = i;
                break;
            }
        }
        if (index >= 0)
        {
            _items[index] = entity;
        }
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(Guid id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            item.IsActive = false; // Soft delete
        }
        return Task.CompletedTask;
    }
}