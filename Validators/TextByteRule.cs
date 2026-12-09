using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace GK_Projekt3.Validators
{
    public class TextByteRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            int val;
            string text = (string)value;

            try
            {
                val = Convert.ToInt16(text);
            }
            catch
            {
                return new ValidationResult(false, "incorrect value (2-256)");
            }

            if(val < 2 || val > 256)
            {
                return new ValidationResult(false, "incorrect value (2-256)");
            }

            return ValidationResult.ValidResult;
        }
    }
}
