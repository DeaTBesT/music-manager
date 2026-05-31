namespace MusicManager.Services
{
    /// <summary>
    /// Interface for file dialogs and user interactions
    /// </summary>
    public interface IDialogService
    {
        Task<string?> BrowseFolderAsync();
        Task ShowErrorAsync(string title, string message);
        Task ShowInfoAsync(string title, string message);
        Task<bool> ShowConfirmAsync(string title, string message);
    }
}
