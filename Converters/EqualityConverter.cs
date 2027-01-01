using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Examath.Core.Converters
{
    /// <summary>
    /// Checks whether the bound value is equal to the converter parameter.
    /// </summary>
    /// <remarks>
    /// Returns <c>Equals(value, parameter)</c>
    /// </remarks>
    public class EqualityConverter : IValueConverter
    {
        /// <summary>
        /// Checks whether <paramref name="value"/> equals <paramref name="parameter"/>
        /// </summary>
        /// <param name="value">The bound value to check</param>
        /// <param name="targetType">Not used. The result is always a <see cref="bool"/>.</param>
        /// <param name="parameter">What to check against</param>
        /// <param name="culture">Not used</param>
        /// <returns><c>Equals(value, parameter)</c>, so both must have the same type</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Equals(value, parameter);
        }

        /// <summary>
        /// Not supported
        /// </summary>
        /// <exception cref="NotImplementedException">Always thrown</exception>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
