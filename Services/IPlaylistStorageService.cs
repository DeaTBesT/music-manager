using MusicManager.Models;

namespace MusicManager.Services
{
    /// <summary>
    /// Interface for playlist persistence operations
    /// </summary>
    public interface IPlaylistStorageService
    {
        Task SavePlaylistAsync(Playlist playlist);
        Task<Playlist?> LoadPlaylistAsync(string playlistId);
        Task<List<Playlist>> LoadAllPlaylistsAsync();
        Task DeletePlaylistAsync(string playlistId);
        string GetPlaylistStoragePath();
    }
}
