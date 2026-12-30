namespace BlockLauncher.Desktop.State;
public sealed record NavigationState(NavigationRoute Current,IReadOnlyList<NavigationRoute> BackStack,IReadOnlyList<NavigationRoute> ForwardStack);