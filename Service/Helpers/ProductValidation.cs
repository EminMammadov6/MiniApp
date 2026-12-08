using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Service.Helpers;

public static class ProductValidation
{
    public static void ValidateCount(int count)
    {
        if (count < 0)
            throw new ShopException(Messages.InvalidCount);
    }

    public static void ValidatePrice(decimal price)
    {
        if (price < 0)
            throw new ShopException(Messages.InvalidPrice);
    }
}
