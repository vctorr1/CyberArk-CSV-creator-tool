using System.Windows;
using System.Windows.Media;

namespace CyberArkCsvGenerator.App.Services;

public sealed class ThemeService : IThemeService
{
    public IReadOnlyList<string> SupportedThemes { get; } = ["Light", "Dark"];
    public string CurrentTheme { get; private set; } = "Light";

    public void ApplyTheme(string themeName)
    {
        var isDark = string.Equals(themeName, "Dark", StringComparison.OrdinalIgnoreCase);
        var resources = System.Windows.Application.Current.Resources;

        resources["WindowBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF111827" : "#FFF5F7FB"));
        resources["CardBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF1F2937" : "#FFFFFFFF"));
        resources["AccentBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF4EA1FF" : "#FF0F6CBD"));
        resources["AccentSoftBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF233044" : "#FFDDEBFA"));
        resources["TextBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FFF9FAFB" : "#FF17202B"));
        resources["MutedBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FFB6C2CF" : "#FF607080"));
        resources["SurfaceBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF16202C" : "#FFF8FAFD"));
        resources["SurfaceAltBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(isDark ? "#FF223042" : "#FFF0F4FA"));
        resources["DangerBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB42318"));

        CurrentTheme = isDark ? "Dark" : "Light";
    }
}
