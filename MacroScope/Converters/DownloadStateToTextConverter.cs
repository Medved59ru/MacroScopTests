using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MacroScope.Models;
using System.Windows.Data;

namespace MacroScope.Converters
{
    public class DownloadStateToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                DownloadState.Idle => "Готов",
                DownloadState.Downloading => "Загрузка...",
                DownloadState.Completed => "Загружено",
                DownloadState.Error => "Ошибка",
                DownloadState.Cancelled => "Отменено",
                _ => "Неизвестно"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DownloadStateToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                DownloadState.Idle => "#FF888888",
                DownloadState.Downloading => "#FF2196F3",
                DownloadState.Completed => "#FF4CAF50",
                DownloadState.Error => "#FFF44336",
                DownloadState.Cancelled => "#FFFF9800",
                _ => "#FF888888"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
