using System.Windows;

namespace MusicManager.Services
{
    /// <summary>
    /// Dialog service implementation using WPF dialogs
    /// </summary>
    public class DialogService : IDialogService
    {
        public async Task<string?> BrowseFolderAsync()
        {
            // Dialog must be called from UI thread, not from Task.Run
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                return await Task.FromResult(dialog.SelectedPath);
            }
            return await Task.FromResult<string?>(null);
        }

        public async Task ShowErrorAsync(string title, string message)
        {
            await Task.Run(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        public async Task ShowInfoAsync(string title, string message)
        {
            await Task.Run(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        public async Task<bool> ShowConfirmAsync(string title, string message)
        {
            return await Task.Run(() =>
            {
                var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
                return result == MessageBoxResult.Yes;
            });
        }
    }
}
