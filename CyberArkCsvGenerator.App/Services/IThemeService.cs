namespace CyberArkCsvGenerator.App.Services;

public interface IThemeService
{
    string CurrentTheme { get; }
    IReadOnlyList<string> SupportedThemes { get; }
    void ApplyTheme(string themeName);
}
