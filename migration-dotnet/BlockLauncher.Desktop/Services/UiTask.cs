namespace BlockLauncher.Desktop.Services;
public sealed record UiTask(Guid Id,string Title,Func<CancellationToken,Task> Work);