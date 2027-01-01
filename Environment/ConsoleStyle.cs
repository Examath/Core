using Examath.Core.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examath.Core.Environment
{
    /// <summary>
    /// Styling for a block in the <see cref="Env.Output"/> console
    /// </summary>
    public enum ConsoleStyle
    {
        /// <summary>
        /// No style is applied
        /// </summary>
        Unset,
        /// <summary>
        /// Heading
        /// </summary>
        H1BlockStyle,
        /// <summary>
        /// Something was added or created
        /// </summary>
        NewBlockStyle,
        /// <summary>
        /// Timing, as used by <see cref="Log.StartTiming(string)"/>
        /// </summary>
        TimeBlockStyle,
        /// <summary>
        /// Invalid format provided by the user or a file
        /// </summary>
        FormatBlockStyle,
        /// <summary>
        /// Warning message
        /// </summary>
        WarningBlockStyle,
        /// <summary>
        /// Error, as used by <see cref="OutputBase.OutException(Exception, string)"/>
        /// </summary>
        ErrorBlockStyle,
        /// <summary>
        /// Meta information about the program itself
        /// </summary>
        MetaBlockStyle,
    }
}
