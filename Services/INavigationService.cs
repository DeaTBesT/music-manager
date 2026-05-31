namespace MusicManager.Services
{
    /// <summary>
    /// Interface for navigation between views
    /// </summary>
    public interface INavigationService
    {
        event EventHandler<NavigationEventArgs>? NavigationRequested;

        void Navigate(string viewName, object? parameter = null);
    }

    public class NavigationEventArgs : EventArgs
    {
        public string ViewName { get; set; } = string.Empty;
        public object? Parameter { get; set; }
    }
}
