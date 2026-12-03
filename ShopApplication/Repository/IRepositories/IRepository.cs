using Domain.Models;

namespace Repository.IRepositories;


public interface IRepository<T> where T : BaseEntity
{
    void Add(T item);
    void Update(T item);

    void Remove(T item);
    T? Find(int id);
   IReadOnlyList<T> GetAll();
}   