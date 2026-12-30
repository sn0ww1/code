namespace BlockLauncher.Desktop.Services;
public interface IDesktopDispatcher { bool CheckAccess();Task InvokeAsync(Action action,CancellationToken ct=default); }