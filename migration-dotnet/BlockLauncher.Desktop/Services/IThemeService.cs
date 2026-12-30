namespace BlockLauncher.Desktop.Services;
public interface IThemeService { string CurrentTheme{get;}event EventHandler? ThemeChanged;Task SetThemeAsync(string theme,CancellationToken ct=default); }