using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MacroScope.Models;
using System.Windows.Data;
using System.Windows;

namespace MacroScope.Converters
{
    public class DownloadingToVisibilityConverter : IValueConverter
    {
        public static DownloadingToVisibilityConverter Instance { get; } = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is DownloadState state && state == DownloadState.Downloading
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
