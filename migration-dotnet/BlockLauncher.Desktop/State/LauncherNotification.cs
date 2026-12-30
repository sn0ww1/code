namespace BlockLauncher.Desktop.State;
public sealed record LauncherNotification(Guid Id,NotificationKind Kind,string Title,string Message,DateTimeOffset CreatedAt,DateTimeOffset? ExpiresAt);