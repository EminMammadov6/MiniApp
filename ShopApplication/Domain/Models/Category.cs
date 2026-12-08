namespace Domain.Models;

public class Category : BaseEntity
{
    private static int _id;

    public Category(string name) : base(++_id, name) { }
}
