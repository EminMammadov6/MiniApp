using Domain.Models;

namespace Service.Services.IServices;

public interface IProductService
{
    Product CreateProduct(string name, decimal price,int count, int categoryId);
    void UpdateProduct(int id, string name, decimal price,int count, int categoryId);
    void DeleteProductById(int id);
    Product GetProductById(int id);
    IEnumerable<Product> SearchProductsByName(string text);
    IEnumerable<Product> SortProductsByPrice();
    IEnumerable<Product> GetAllProducts();
    IEnumerable<Product> FilterProductsByCategoryName(string name);
}
