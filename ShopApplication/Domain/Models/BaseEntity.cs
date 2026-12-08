
namespace Domain.Models;

public abstract class BaseEntity
{
    public int Id { get; }
    public string Name { get; set; }
    public DateTime CreatedDate { get; }

    protected BaseEntity(int id, string name)
    {
        Id = id;
        Name = name;
        CreatedDate = DateTime.Now;
    }
}
