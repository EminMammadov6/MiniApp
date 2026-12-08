using Domain.Models;
using Repository.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _items;
    private readonly IRepository<Product> _products;

    public CategoryService(IRepository<Category> items, IRepository<Product> products)
    {
        _items = items;
        _products = products;
    }

    public Category CreateCategory(string name)
    {
        string normalizedName = NameExtensions.NormalizeCategoryName(name, Messages.EmptyName);
        EnsureUniqueCategoryName(normalizedName);

        var category = new Category(normalizedName);
        _items.Add(category);
        return category;
    }

    public void UpdateCategory(int id, string name)
    {
        var category = GetCategoryById(id);
        string normalizedName = NameExtensions.NormalizeCategoryName(name, Messages.EmptyName);
        EnsureUniqueCategoryName(normalizedName, category.Id);

        category.Name = normalizedName;
        _items.Update(category);
    }

    private void EnsureUniqueCategoryName(string name, int? exceptId = null)
    {
        bool duplicateExists = _items.GetAll().Any(category =>
            category.Id != exceptId &&
            StringComparer.OrdinalIgnoreCase.Equals(category.Name, name));

        if (duplicateExists)
            throw new ShopException(Messages.DuplicateCategoryName);
    }

    public void DeleteCategoryById(int id)
    {
        var category = GetCategoryById(id);
        if (_products.GetAll().Any(product => product.Category.Id == id))
            throw new ShopException(Messages.CategoryHasProducts);
        _items.Remove(category);
    }

    public Category GetCategoryById(int id)
    {
        if (id <= 0)
            throw new ShopException(Messages.InvalidId);
        return _items.Find(id) ?? throw new ShopException(Messages.CategoryNotFound);
    }

    public IEnumerable<Category> SearchCategoriesByName(string text)
    {
        string searchText = NameExtensions.NormalizeRequiredText(text, Messages.EmptySearchText);
        return _items.GetAll().Where(item => item.Name.ContainsName(searchText));
    }

    public IEnumerable<Category> SortCategoriesByName()
    {
        return _items.GetAll().OrderBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase);
    }

    public IEnumerable<Category> GetAllCategories()
    {
        return _items.GetAll();
    }
}
