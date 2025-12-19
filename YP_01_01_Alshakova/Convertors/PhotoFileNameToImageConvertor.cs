using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting.Lifetime;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace YP_01_01_Alshakova.Convertors
{
    public class PhotoFileNameToImageConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var fileName = value as string;

            // Базовый путь к exe (обычно bin/Debug или bin/Release)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            // Папка с картинками
            var imagesDir = Path.Combine(baseDir, "images");

            // Если значение пустое — подставляем картинку по умолчанию
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "picture.png";

            var fullPath = Path.Combine(imagesDir, fileName);

            if (!File.Exists(fullPath))
            {
                // Можно вернуть null, тогда Image будет пустым
                fileName = "picture.png";
            }

            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze(); // чтобы не было проблем с потоками

            return bitmap;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
