


public class Product : BaseEntity
{
    public decimal Price { get; private set; }
    public int Count { get; private set; }
    public Category Category { get;private set; }
    public Product(string name, decimal price, int count, Category category) : base(name)
    {
        Price = price;
        Count = Count;
        Category = category;
    }
    public void Uptade(string name, decimal price, int count, Category category)
    {
        Name = name;
        Price = price;
        Count = count;
        Category = category;
    }
}