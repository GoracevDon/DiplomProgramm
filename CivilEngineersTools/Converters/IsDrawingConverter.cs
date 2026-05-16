using System;
using System.Globalization;
using System.Windows.Data;

namespace CivilEngineersTools.Converters
{
    public class IsDrawingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int typeId)
            {
                return typeId == 1; // Чертеж
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}