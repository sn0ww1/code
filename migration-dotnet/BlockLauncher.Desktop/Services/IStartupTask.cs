namespace BlockLauncher.Desktop.Services;
public interface IStartupTask { int Order{get;}Task ExecuteAsync(CancellationToken ct=default); }