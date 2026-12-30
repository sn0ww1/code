using BlockLauncher.Desktop.State;
namespace BlockLauncher.Desktop.Services;
public interface ILauncherNavigationService { NavigationState State{get;}void Navigate(NavigationRoute route);bool Back();bool Forward(); }