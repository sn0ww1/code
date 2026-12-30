namespace BlockLauncher.Desktop.Services;
public interface ILocalizationService { string CurrentCulture{get;}string Get(string key);Task SetCultureAsync(string culture,CancellationToken ct=default); }