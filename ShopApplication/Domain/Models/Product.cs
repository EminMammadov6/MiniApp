
namespace Domain.Models;

public class Product : BaseEntity
{
    private static int _id;

    public decimal Price { get; private set; }
    public int Count { get; private set; }
    public Category Category { get; private set; }

    public Product(string name, decimal price, int count, Category category) : base(++_id, name)
    {
        Price = price;
        Count = count;
        Category = category;
    }

    public void Update(string name, decimal price, int count, Category category)
    {
        Name = name;
        Price = price;
        Count = count;
        Category = category;
    }
}
