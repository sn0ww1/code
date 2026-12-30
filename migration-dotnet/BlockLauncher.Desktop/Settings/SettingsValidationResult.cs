namespace BlockLauncher.Desktop.Settings;
public sealed record SettingsValidationResult(bool IsValid,IReadOnlyList<string> Errors);