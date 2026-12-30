namespace BlockLauncher.Desktop.Services;
public interface IShutdownTask { int Order{get;}Task ExecuteAsync(CancellationToken ct=default); }