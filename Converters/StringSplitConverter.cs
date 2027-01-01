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
    /// Splits a string and returns one of its parts
    /// </summary>
    public class StringSplitConverter : IValueConverter
    {
        /// <summary>
        /// Splits <paramref name="value"/> and returns one part
        /// </summary>
        /// <param name="value">The value to split. Must not be null.</param>
        /// <param name="targetType">Not used</param>
        /// <param name="parameter">A <see cref="StringSplitConverterParameter"/>. Otherwise the text before the first space is returned.</param>
        /// <param name="culture">Not used</param>
        /// <returns>The chosen part, or the last part if there are too few</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string input = value.ToString() ?? "";
            if (parameter is StringSplitConverterParameter stringSplitConverterParameter)
            {
                string[] parts = input.Split(stringSplitConverterParameter.Separator);
                return parts[Math.Min(parts.Length - 1, stringSplitConverterParameter.Index)];
            }
            else return input.Split(' ')[0];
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

    /// <summary>
    /// Represents the options of a <see cref="StringSplitConverter"/>
    /// </summary>
    public class StringSplitConverterParameter
    {
        /// <summary>
        /// Gets or sets the text to split by
        /// </summary>
        public string Separator { get; set; } = " ";
        /// <summary>
        /// Gets or sets the zero-based part to return
        /// </summary>
        public int Index { get; set; } = 0;

        /// <summary>
        /// Creates options that return the text before the first space
        /// </summary>
        public StringSplitConverterParameter()
        {

        }
    }
}