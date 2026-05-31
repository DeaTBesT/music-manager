using MusicManager.Models;

namespace MusicManager.Services
{
    /// <summary>
    /// Interface for reading audio file metadata
    /// </summary>
    public interface ITagReaderService
    {
        Task<Track?> ReadTagsAsync(string filePath);
    }
}
