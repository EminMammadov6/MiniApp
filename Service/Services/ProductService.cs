using Domain.Models;
using Repository.IRepositories;
using Service.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extentions;
using Service.Services.IServices;

namespace Service.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _items;
    private readonly IRepository<Category> _categories;

    public ProductService(IRepository<Product> items, IRepository<Category> categories)
    {
        _items = items;
        _categories = categories;
    }

    public Product CreateProduct(string name, decimal price,int count, int categoryId)
    {
        string productName = NameExtensions.NormalizeRequiredText(name, Messages.EmptyName);
        ProductValidation.ValidateCount(count);
        ProductValidation.ValidatePrice(price);
        var category = FindCategory(categoryId);
        var product = new Product(productName,price, count, category);
        _items.Add(product);
        return product;
    }

    public void UpdateProduct(int id, string name, decimal price,int count, int categoryId)
    {
        var product = GetProductById(id);
        string productName = NameExtensions.NormalizeRequiredText(name, Messages.EmptyName);
        ProductValidation.ValidateCount(count);
        ProductValidation.ValidatePrice(price);
        var category = FindCategory(categoryId);

        product.Update(productName,price, count, category);
        _items.Update(product);
    }

    public void DeleteProductById(int id)
    {
        _items.Remove(GetProductById(id));
    }

    public Product GetProductById(int id)
    {
        if (id <= 0)
            throw new ShopException(Messages.InvalidId);
        return _items.Find(id) ?? throw new ShopException(Messages.ProductNotFound);
    }

    public IEnumerable<Product> SearchProductsByName(string text)
    {
        string searchText = NameExtensions.NormalizeRequiredText(text, Messages.EmptySearchText);
        return _items.GetAll().Where(item => item.Name.ContainsName(searchText));
    }

    public IEnumerable<Product> SortProductsByPrice()
    {
        return _items.GetAll().OrderBy(item => item.Price);
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _items.GetAll();
    }

    public IEnumerable<Product> FilterProductsByCategoryName(string name)
    {
        string categoryName = NameExtensions.NormalizeRequiredText(name, Messages.EmptyName);
        return _items.GetAll().Where(item => item.Category.Name.MatchesName(categoryName));
    }

    private Category FindCategory(int id)
    {
        if (id <= 0)
            throw new ShopException(Messages.InvalidId);
        return _categories.Find(id) ?? throw new ShopException(Messages.CategoryNotFound);
    }
}
