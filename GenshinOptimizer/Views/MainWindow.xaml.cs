using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace GenshinOptimizer.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }

    // Used by the connection status dot in the nav bar
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c) =>
            value is true
                ? Color.FromRgb(129, 199, 132)   // green
                : Color.FromRgb(229, 115, 115);   // red
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }
}
