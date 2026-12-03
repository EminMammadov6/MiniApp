using Domain.Models;
using Repository.IRepositories;

namespace Repository.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly List<T> _items;
        
    public InMemoryRepository(List<T> items)
    {
        _items = items;
    }
    public void Add(T item)
    {
        _items.Add(item);

    }
    public void Update (T item)
    {
        int index = _items.FindIndex(x => x.Id == item.Id);
        if (index < 0)
        throw new KeyNotFoundException ($"ID-si {item.Id} olan obyekt tapılmadı.");

        _items[index] = item;
         
    }

    public void Remove(T item)
    {
        _items.Remove(item);
    }
    public T? Find(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id);
    }
    public IReadOnlyList<T> GetAll()
    {
        return _items.AsReadOnly();
    }
}