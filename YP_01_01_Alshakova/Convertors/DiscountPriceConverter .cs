using System;
using System.Globalization;
using System.Windows.Data;

namespace YP_01_01_Alshakova.Convertors
{
    public class DiscountPriceConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2) return "";

            if (values[0] == null || values[1] == null) return "";

            decimal price;
            decimal discount;

            try
            {
                price = System.Convert.ToDecimal(values[0], culture);
                discount = System.Convert.ToDecimal(values[1], culture);
            }
            catch
            {
                return "";
            }

            if (discount <= 0) return "";

            var finalPrice = price * (100m - discount) / 100m;

            // формат вывода
            return finalPrice.ToString("0.##", culture);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
