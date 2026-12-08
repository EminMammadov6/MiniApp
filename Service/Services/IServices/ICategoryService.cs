using Domain.Models;

namespace Service.Services.IServices;

public interface ICategoryService
{
    Category CreateCategory(string name);
    void UpdateCategory(int id, string name);
    void DeleteCategoryById(int id);
    Category GetCategoryById(int id);
    IEnumerable<Category> SearchCategoriesByName(string text);
    IEnumerable<Category> SortCategoriesByName();
    IEnumerable<Category> GetAllCategories();
}
