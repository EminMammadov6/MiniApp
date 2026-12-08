
using Domain.Models;
using Service.Helpers;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;
using System.Globalization;

namespace ShopApplication.Controllers;

public class ShopController
{
    private readonly ICategoryService _categories;
    private readonly IProductService _products;

    public ShopController(ICategoryService categories, IProductService products)
    {
        _categories = categories;
        _products = products;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("""
                1. Kateqoriya yarat
                2. Kateqoriyanı yenilə
                3. Kateqoriyanı sil
                4. Kateqoriyanı Id ilə göstər
                5. Kateqoriyaları ada görə sırala
                6. Kateqoriyaları ada görə axtar
                7. Bütün kateqoriyaları göstər
                8. Məhsul yarat
                9. Məhsulu yenilə
                10. Məhsulu sil
                11. Məhsulu Id ilə göstər
                12. Məhsulları ada görə axtar
                13. Məhsulları kateqoriya adına görə filtrlə
                14. Məhsulları qiymətə görə sırala
                15. Bütün məhsulları göstər
                0. Çıxış
                """);
            try
            {
                MenuOption choice = ReadMenuOption();
                if (choice == MenuOption.Exit)
                    return;
                Console.WriteLine();
                Execute(choice);
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (OperationCanceledException)
            {
                WriteResult("Əməliyyat ləğv edildi.");
            }
            catch (Exception ex) when (ex is ShopException or KeyNotFoundException)
            {
                WriteResult(ex.Message);
            }
        }
    }

    private void Execute(MenuOption option)
    {
        switch (option)
        {
            case MenuOption.CreateCategory:
                Show(_categories.CreateCategory(ReadName("Kateqoriya adı")));
                break;
            case MenuOption.UpdateCategory:
                _categories.UpdateCategory(ReadCategory().Id, ReadName("Yeni ad"));
                WriteResult("Yeniləndi.");
                break;
            case MenuOption.DeleteCategoryById:
                DeleteById("Kateqoriyanın ID-si", _categories.DeleteCategoryById);
                break;
            case MenuOption.GetCategoryById:
                Show(ReadCategory());
                break;
            case MenuOption.SortCategoriesByName:
                Print(_categories.SortCategoriesByName(), Show, Messages.EmptyList);
                break;
            case MenuOption.SearchCategoriesByName:
                Print(_categories.SearchCategoriesByName(ReadSearchText()), Show, Messages.NoMatches);
                break;
            case MenuOption.GetAllCategories:
                Print(_categories.GetAllCategories(), Show, Messages.EmptyList);
                break;
            case MenuOption.CreateProduct:
                if (_categories.GetAllCategories().Any())
                    Show(_products.CreateProduct(ReadName("Məhsul adı"), ReadPrice(),ReadCount(), ReadCategoryId()));
                else
                    WriteResult("Məhsul yaratmaq üçün əvvəlcə kateqoriya yaradın.");
                break;
            case MenuOption.UpdateProduct:
                _products.UpdateProduct(ReadProduct().Id, ReadName("Yeni ad"),  ReadPrice(),ReadCount(), ReadCategoryId());
                WriteResult("Yeniləndi.");
                break;
            case MenuOption.DeleteProductById:
                DeleteById("Məhsulun ID-si", _products.DeleteProductById);
                break;
            case MenuOption.GetProductById:
                if (_products.GetAllProducts().Any())
                    Show(ReadProduct());
                else
                    WriteResult("Məhsul siyahısı boşdur.");
                break;
            case MenuOption.SearchProductsByName:
                Print(_products.SearchProductsByName(ReadSearchText()), Show, Messages.NoMatches);
                break;
            case MenuOption.FilterProductsByCategoryName:
                Print(_products.FilterProductsByCategoryName(ReadName("Kateqoriyanın tam adı")), Show, Messages.NoMatches);
                break;
            case MenuOption.SortProductsByPrice:
                Print(_products.SortProductsByPrice(), Show, Messages.EmptyList);
                break;
            case MenuOption.GetAllProducts:
                Print(_products.GetAllProducts(), Show, Messages.EmptyList);
                break;
        }
    }

    private static T ReadValue<T>(string prompt, Func<string, T> parse)
    {
        while (true)
        {
            Console.Write(prompt + ": ");
            string input = Console.ReadLine() ?? throw new EndOfStreamException();

            if (string.Equals(input.Trim(), ":geri", StringComparison.OrdinalIgnoreCase))
                throw new OperationCanceledException();

            try
            {
                return parse(input);
            }
            catch (Exception ex) when (ex is FormatException or ShopException)
            {
                Console.WriteLine(ex.Message);
                WriteResult("Menyuya qayıtmaq üçün :geri yazın.");
            }
        }
    }

    private static MenuOption ReadMenuOption() => ReadValue("Seçim", input =>
    {
        var option = (MenuOption)ParseInt(input);
        if (!Enum.IsDefined(option))
            throw new FormatException("0–15 arasında seçim edin.");
        return option;
    });

    private static string ReadName(string prompt) =>
        ReadValue(prompt, input => NameExtensions.NormalizeRequiredText(input, Messages.EmptyName));

    private static string ReadSearchText() =>
        ReadValue("Axtarış mətni", input => NameExtensions.NormalizeRequiredText(input, Messages.EmptySearchText));

    private static T ReadEntity<T>(string prompt, Func<int, T> find) =>
        ReadValue(prompt, input => find(ParseInt(input)));

    private Category ReadCategory() => ReadEntity("Kateqoriyanın ID-si", _categories.GetCategoryById);

    private int ReadCategoryId() => ReadEntity("Mövcud kateqoriyanın ID-si", _categories.GetCategoryById).Id;

    private Product ReadProduct() => ReadEntity("Məhsulun ID-si", _products.GetProductById);

    private static void DeleteById(string prompt, Action<int> delete)
    {
        ReadValue(prompt, input =>
        {
            int id = ParseInt(input);
            delete(id);
            return id;
        });
        WriteResult("Silindi.");
    }

    private static int ParseInt(string input)
    {
        if (int.TryParse(input, out int value))
            return value;
        throw new FormatException("Tam ədəd daxil edin.");
    }

    private static int ReadCount() => ReadValue("Say", input =>
    {
        int count = ParseInt(input);
        ProductValidation.ValidateCount(count);
        return count;
    });

    private static decimal ReadPrice() => ReadValue("Qiymət", input =>
    {
        input = input.Trim().Replace(',', '.');
        if (!decimal.TryParse(input, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal price))
            throw new FormatException("Qiyməti ədəd kimi daxil edin.");

        ProductValidation.ValidatePrice(price);
        return price;
    });

    private static void Show(Category item) =>
        WriteResult($"Kateqoriyanın ID-si: {item.Id} | Ad: {item.Name} | Yaradılma tarixi: {item.CreatedDate:dd.MM.yyyy HH:mm:ss}");

    private static void Show(Product item) =>
        WriteResult($"Məhsulun ID-si: {item.Id} | Ad: {item.Name} | Say: {item.Count} | Qiymət: {item.Price} | " +
            $"Kateqoriya: {item.Category.Name} | Yaradılma tarixi: {item.CreatedDate:dd.MM.yyyy HH:mm:ss}");

    private static void WriteResult(string message)
    {
        Console.WriteLine(message);
        Console.WriteLine();
    }

    private static void Print<T>(IEnumerable<T> items, Action<T> show, string emptyMessage)
    {
        bool found = false;
        foreach (T item in items)
        {
            show(item);
            found = true;
        }
        if (!found)
            WriteResult(emptyMessage);
    }
}
