namespace MusicManager.Services
{
    /// <summary>
    /// Navigation service implementation
    /// </summary>
    public class NavigationService : INavigationService
    {
        public event EventHandler<NavigationEventArgs>? NavigationRequested;

        public void Navigate(string viewName, object? parameter = null)
        {
            NavigationRequested?.Invoke(this, new NavigationEventArgs
            {
                ViewName = viewName,
                Parameter = parameter
            });
        }
    }
}
