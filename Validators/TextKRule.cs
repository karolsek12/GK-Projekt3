using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace GK_Projekt3.Validators
{
    public class TextKRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            int val;
            string text = (string)value;

            try
            {
                val = Convert.ToInt32(text);
            }
            catch
            {
                return new ValidationResult(false, "incorrect value (2-16777216)");
            }

            if (val < 2 || val > 16777216)
            {
                return new ValidationResult(false, "incorrect value (2-16777216)");
            }

            return ValidationResult.ValidResult;
        }
    }
}
