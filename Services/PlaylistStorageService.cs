using MusicManager.Models;
using System.Text.Json;
using System.IO;

namespace MusicManager.Services
{
    /// <summary>
    /// Playlist storage service for JSON persistence
    /// </summary>
    public class PlaylistStorageService : IPlaylistStorageService
    {
        private readonly string _storagePath;

        public PlaylistStorageService()
        {
            _storagePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MusicManager",
                "Playlists"
            );

            Directory.CreateDirectory(_storagePath);
        }

        public async Task SavePlaylistAsync(Playlist playlist)
        {
            try
            {
                string filePath = GetPlaylistFilePath(playlist.Id);
                playlist.ModifiedDate = DateTime.Now;

                string json = JsonSerializer.Serialize(playlist, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving playlist: {ex.Message}");
                throw;
            }
        }

        public async Task<Playlist?> LoadPlaylistAsync(string playlistId)
        {
            try
            {
                string filePath = GetPlaylistFilePath(playlistId);

                if (!File.Exists(filePath))
                    return null;

                string json = await File.ReadAllTextAsync(filePath);
                var playlist = JsonSerializer.Deserialize<Playlist>(json);

                if (playlist != null)
                {
                    playlist.SyncTracksToCopy();
                }

                return playlist;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading playlist: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Playlist>> LoadAllPlaylistsAsync()
        {
            var playlists = new List<Playlist>();

            try
            {
                if (!Directory.Exists(_storagePath))
                    return playlists;

                var files = Directory.GetFiles(_storagePath, "*.json");

                foreach (var file in files)
                {
                    try
                    {
                        string json = await File.ReadAllTextAsync(file);
                        var playlist = JsonSerializer.Deserialize<Playlist>(json);

                        if (playlist != null)
                        {
                            playlist.SyncTracksToCopy();
                            playlists.Add(playlist);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error loading playlist from {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading playlists: {ex.Message}");
            }

            return playlists;
        }

        public async Task DeletePlaylistAsync(string playlistId)
        {
            try
            {
                string filePath = GetPlaylistFilePath(playlistId);

                if (File.Exists(filePath))
                {
                    await Task.Run(() => File.Delete(filePath));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting playlist: {ex.Message}");
                throw;
            }
        }

        public string GetPlaylistStoragePath() => _storagePath;

        private string GetPlaylistFilePath(string playlistId)
        {
            return Path.Combine(_storagePath, $"{playlistId}.json");
        }
    }
}
