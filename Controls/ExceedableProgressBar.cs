using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Examath.Core.Controls
{
    /// <summary>
    /// Progress bar that visually indicates if value has been exceeded
    /// </summary>
    public class ExceedableProgressBar : Control
    {
        //https://www.wpftutorial.net/HowToCreateACustomControl.html
        static ExceedableProgressBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ExceedableProgressBar), new FrameworkPropertyMetadata(typeof(ExceedableProgressBar)));
        }
    }
}
