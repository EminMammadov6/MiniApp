using Domain.Models;

namespace Repository.Data;

public class AppDbContext<T> where T : BaseEntity
{
    public List<T> _datas;
    public AppDbContext()
    {
        _datas = new List<T>();
    }

}