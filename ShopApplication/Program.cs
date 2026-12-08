using System.Globalization;
using System.Text;
using Domain.Models;
using Repository.Data;
using Repository.Repositories;
using Service.Services;
using ShopApplication.Controllers;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("az-Latn-AZ");

var categoryContext = new AppDbContext<Category>();
var productContext = new AppDbContext<Product>();
var categories = new InMemoryRepository<Category>(categoryContext._datas);
var products = new InMemoryRepository<Product>(productContext._datas);
var categoryService = new CategoryService(categories, products);
var productService = new ProductService(products, categories);

var controller = new ShopController(categoryService, productService);
controller.Run();
Console.ReadKey();