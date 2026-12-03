
public abstract class BaseEntity
{
    public static int _nextId = 1;

   
    public int Id { get; }
    public string Name { get; set; }
    public DateTime CreatedDate { get; }

    protected BaseEntity(string name)
    {
        Id = _nextId++;
        Name = name;
        CreatedDate = DateTime.Now;
    }

}