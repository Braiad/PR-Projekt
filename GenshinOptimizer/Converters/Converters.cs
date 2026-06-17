using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace GenshinOptimizer.Converters
{
    public class ElementColorConverter : IValueConverter
    {
        private static readonly Dictionary<string, string> Colors = new()
        {
            ["Pyro"]="Ff6B35",["Hydro"]="4FC3F7",["Electro"]="CE93D8",
            ["Cryo"]="80DEEA",["Anemo"]="80CBC4",["Geo"]="FFD54F",["Dendro"]="AED581",
        };
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is string el && Colors.TryGetValue(el, out var h))
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#" + h));
            return new SolidColorBrush(Color.FromRgb(160,150,130));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class ElementBgConverter : IValueConverter
    {
        private static readonly Dictionary<string, string> Bgs = new()
        {
            ["Pyro"]="2A1510",["Hydro"]="0D1E2A",["Electro"]="1E1228",
            ["Cryo"]="0D1E22",["Anemo"]="0D1E1C",["Geo"]="1E1A0D",["Dendro"]="121A0D",
        };
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is string el && Bgs.TryGetValue(el, out var h))
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#" + h));
            return new SolidColorBrush(Color.FromRgb(26,26,46));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class StarColorConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            int s = v is int i ? i : 3;
            string h = s == 5 ? "#C8A96E" : s == 4 ? "#A78BCA" : "#6CA0D6";
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(h));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is true ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v != null ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class InverseNullToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v == null ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class NullToBoolConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) => v != null;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class DmgBonusConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is double d ? $"+{d * 100:F0}% DMG" : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class RecommendedColorConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            bool rec = v is true;
            return new SolidColorBrush(rec
                ? (Color)ColorConverter.ConvertFromString("#81C784")
                : (Color)ColorConverter.ConvertFromString("#6A6050"));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class RecommendedBorderColorConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            bool rec = v is true;
            return new SolidColorBrush(rec
                ? (Color)ColorConverter.ConvertFromString("#3A5A3A")
                : (Color)ColorConverter.ConvertFromString("#2A2840"));
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class RecommendedLabelConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is true ? "★ DOPORUČENO" : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class InitialsConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            if (v is not string name || string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2) return $"{parts[0][0]}{parts[1][0]}";
            return name.Length >= 2 ? name[..2].ToUpper() : name.ToUpper();
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }

    public class NullToEditTitleConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v == null ? "NOVÁ ZBRAŇ" : "UPRAVIT ZBRAŇ";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }
}
