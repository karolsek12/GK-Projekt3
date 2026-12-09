using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace GK_Projekt3.Converters
{
    public class IntToEnabled : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int groupNum = System.Convert.ToInt16(parameter.ToString());
            int chosen = (int)value;

            if (groupNum == 0 && chosen <= 3)
                return true;

            if (groupNum == 1 && chosen == 1)
                return true;

            if (groupNum == 2 && chosen == 4)
                return true;

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();//conversion this way will never happen
        }
    }
}
