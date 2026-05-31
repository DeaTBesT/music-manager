using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicManager.Models;
using MusicManager.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Resources;

namespace MusicManager.ViewModels
{
    /// <summary>
    /// Main ViewModel for the application
    /// </summary>
    public partial class MainViewModel : ObservableObject, IDisposable
    {
        private readonly ITagReaderService _tagReaderService;
        private readonly IPlaylistStorageService _storageService;
        private readonly IDialogService _dialogService;
        private readonly PlayerViewModel _playerViewModel;
        private readonly VisualizerViewModel _visualizerViewModel;
        private CancellationTokenSource? _scanTokenSource;
        private bool _isDarkTheme = true;

        [ObservableProperty]
        private ObservableCollection<Playlist> playlists = new();

        [ObservableProperty]
        private ObservableCollection<Track> allTracks = new();

        [ObservableProperty]
        private ObservableCollection<Track> displayedTracks = new();

        [ObservableProperty]
        private Playlist? selectedPlaylist;

        [ObservableProperty]
        private Track? selectedTrack;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private int scanProgress;

        [ObservableProperty]
        private int scanMaxProgress;

        [ObservableProperty]
        private bool isScanningInProgress;

        [ObservableProperty]
        private string statusMessage = "Ready";

        public PlayerViewModel PlayerViewModel => _playerViewModel;
        public VisualizerViewModel VisualizerViewModel => _visualizerViewModel;

        public MainViewModel(
            ITagReaderService tagReaderService,
            IPlaylistStorageService storageService,
            IDialogService dialogService,
            PlayerViewModel playerViewModel,
            VisualizerViewModel visualizerViewModel)
        {
            _tagReaderService = tagReaderService;
            _storageService = storageService;
            _dialogService = dialogService;
            _playerViewModel = playerViewModel;
            _visualizerViewModel = visualizerViewModel;

            LoadPlaylists();
            ApplyTheme();
        }

        private async void LoadPlaylists()
        {
            try
            {
                var loadedPlaylists = await _storageService.LoadAllPlaylistsAsync();
                foreach (var playlist in loadedPlaylists)
                {
                    Playlists.Add(playlist);
                }

                if (Playlists.Count == 0)
                {
                    // Create default playlist
                    var defaultPlaylist = new Playlist { Name = "My First Playlist" };
                    await _storageService.SavePlaylistAsync(defaultPlaylist);
                    Playlists.Add(defaultPlaylist);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading playlists: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task CreatePlaylist()
        {
            var newPlaylist = new Playlist { Name = $"Playlist {Playlists.Count + 1}" };
            await _storageService.SavePlaylistAsync(newPlaylist);
            Playlists.Add(newPlaylist);
            SelectedPlaylist = newPlaylist;
            StatusMessage = "Playlist created";
        }

        [RelayCommand]
        public async Task DeletePlaylist(Playlist? playlist)
        {
            if (playlist == null)
                return;

            bool confirm = await _dialogService.ShowConfirmAsync(
                "Delete Playlist",
                $"Are you sure you want to delete '{playlist.Name}'?"
            );

            if (confirm)
            {
                await _storageService.DeletePlaylistAsync(playlist.Id);
                Playlists.Remove(playlist);

                if (SelectedPlaylist == playlist)
                {
                    SelectedPlaylist = Playlists.FirstOrDefault();
                }

                StatusMessage = "Playlist deleted";
            }
        }

        [RelayCommand]
        public async Task RenamePlaylist(Playlist? playlist)
        {
            if (playlist == null)
                return;

            // For now, just update the name (you could add a dialog here)
            playlist.Name = $"{playlist.Name} (Renamed)";
            await _storageService.SavePlaylistAsync(playlist);
            StatusMessage = "Playlist renamed";
        }

        [RelayCommand]
        public async Task AddTracksFromFolder()
        {
            string? folderPath = await _dialogService.BrowseFolderAsync();

            if (folderPath == null)
                return;

            await ScanFolderAsync(folderPath);
        }

        private async Task ScanFolderAsync(string folderPath)
        {
            IsScanningInProgress = true;
            ScanProgress = 0;
            _scanTokenSource = new CancellationTokenSource();
            var token = _scanTokenSource.Token;

            try
            {
                StatusMessage = "Scanning folder...";

                // Get all audio files
                var audioFiles = new List<string>();
                await Task.Run(() => GatherAudioFiles(folderPath, audioFiles), token);

                ScanMaxProgress = audioFiles.Count;

                // Read tags for each file
                int processedCount = 0;
                foreach (var filePath in audioFiles)
                {
                    token.ThrowIfCancellationRequested();

                    try
                    {
                        var track = await _tagReaderService.ReadTagsAsync(filePath);

                        if (track != null && !AllTracks.Any(t => t.FilePath == filePath))
                        {
                            AllTracks.Add(track);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error processing file {filePath}: {ex.Message}");
                    }

                    ScanProgress = ++processedCount;
                }

                UpdateDisplayedTracks();
                StatusMessage = $"Scan complete: {AllTracks.Count} tracks found";
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Scan cancelled";
            }
            catch (Exception ex)
            {
                await _dialogService.ShowErrorAsync("Scan Error", ex.Message);
                StatusMessage = "Scan failed";
            }
            finally
            {
                IsScanningInProgress = false;
                _scanTokenSource?.Dispose();
            }
        }

        private void GatherAudioFiles(string folderPath, List<string> audioFiles)
        {
            try
            {
                var directory = new DirectoryInfo(folderPath);

                // Search current directory
                foreach (var file in directory.GetFiles())
                {
                    string extension = file.Extension.ToLower();
                    if (extension == ".mp3" || extension == ".wav" || extension == ".flac")
                    {
                        audioFiles.Add(file.FullName);
                    }
                }

                // Recursively search subdirectories
                foreach (var subdir in directory.GetDirectories())
                {
                    GatherAudioFiles(subdir.FullName, audioFiles);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Access denied: {ex.Message}");
            }
        }

        [RelayCommand]
        public void AddTrackToPlaylist(Track? track)
        {
            if (track == null)
                return;

            // If no playlist is selected, choose the first one or create a default
            if (SelectedPlaylist == null)
            {
                if (Playlists.Any())
                {
                    SelectedPlaylist = Playlists.First();
                }
                else
                {
                    var newPl = new Playlist { Name = "Default Playlist" };
                    Playlists.Add(newPl);
                    SelectedPlaylist = newPl;
                    _ = _storageService.SavePlaylistAsync(newPl);
                }
            }

            if (SelectedPlaylist != null && !SelectedPlaylist.Tracks.Any(t => t.Id == track.Id))
            {
                SelectedPlaylist.Tracks.Add(track);
                SelectedPlaylist.TracksCopy.Add(track);

                // Auto-save
                _ = _storageService.SavePlaylistAsync(SelectedPlaylist);
                StatusMessage = $"Added '{track.Title}' to playlist";
            }
        }

        [RelayCommand]
        public void AddTrackRow(object? parameter)
        {
            if (parameter is Track track)
            {
                AddTrackToPlaylistCommand.Execute(track);
            }
        }

        [RelayCommand]
        public async Task RemoveTrackFromPlaylist(Track? track)
        {
            if (track == null || SelectedPlaylist == null)
                return;

            SelectedPlaylist.Tracks.Remove(track);
            SelectedPlaylist.TracksCopy.Remove(track);

            await _storageService.SavePlaylistAsync(SelectedPlaylist);
            StatusMessage = $"Removed '{track.Title}' from playlist";
        }

        [RelayCommand]
        public void PlayTrack(Track? track)
        {
            if (track == null)
                return;

            var playlistToPlay = SelectedPlaylist?.Tracks ?? AllTracks.ToList();
            _playerViewModel.SetPlaylist(playlistToPlay);
            _playerViewModel.PlayTrackCommand.Execute(track);
        }

        [RelayCommand]
        public void PlayTrackRow(object? parameter)
        {
            if (parameter is Track track)
            {
                PlayTrackCommand.Execute(track);
            }
        }

        [RelayCommand]
        public void PlayNowRow(object? parameter)
        {
            if (parameter is Track track)
            {
                var playlistToPlay = SelectedPlaylist?.Tracks ?? AllTracks.ToList();
                _playerViewModel.SetPlaylist(playlistToPlay);
                _playerViewModel.PlayTrackCommand.Execute(track);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            UpdateDisplayedTracks();
        }

        private void UpdateDisplayedTracks()
        {
            DisplayedTracks.Clear();

            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? AllTracks.ToList()
                : AllTracks
                    .Where(t => t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                t.Artist.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            foreach (var track in filtered)
            {
                DisplayedTracks.Add(track);
            }
        }

        [RelayCommand]
        public void ToggleTheme()
        {
            _isDarkTheme = !_isDarkTheme;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            try
            {
                var app = Application.Current;

                app.Resources.MergedDictionaries.Clear();

                if (_isDarkTheme)
                {
                    // Add Material Design Dark Theme
                    var darkTheme = new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Dark.xaml", UriKind.Absolute)
                    };

                    var colorTheme = new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/MaterialDesignColors;component/Themes/Recommended/Primary/MaterialDesignColor.Indigo.xaml", UriKind.Absolute)
                    };

                    app.Resources.MergedDictionaries.Add(darkTheme);
                    app.Resources.MergedDictionaries.Add(colorTheme);
                }
                else
                {
                    // Add Material Design Light Theme
                    var lightTheme = new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Light.xaml", UriKind.Absolute)
                    };

                    var colorTheme = new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/MaterialDesignColors;component/Themes/Recommended/Primary/MaterialDesignColor.Indigo.xaml", UriKind.Absolute)
                    };

                    app.Resources.MergedDictionaries.Add(lightTheme);
                    app.Resources.MergedDictionaries.Add(colorTheme);
                }

                StatusMessage = _isDarkTheme ? "Dark theme applied" : "Light theme applied";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Theme error: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Theme error: {ex}");
            }
        }

        [RelayCommand]
        public void CancelScan()
        {
            _scanTokenSource?.Cancel();
        }

        public void Cleanup()
        {
            _playerViewModel.Cleanup();
            _visualizerViewModel.Cleanup();
        }

        public void Dispose()
        {
            Cleanup();
            _scanTokenSource?.Dispose();
        }
    }
}
