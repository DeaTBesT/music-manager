using TagLib;
using MusicManager.Models;
using System.IO;

namespace MusicManager.Services
{
    /// <summary>
    /// Tag reader service using TagLib# for metadata extraction
    /// </summary>
    public class TagReaderService : ITagReaderService
    {
        private static readonly string[] SupportedExtensions = { ".mp3", ".wav", ".flac" };

        public async Task<Track?> ReadTagsAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!System.IO.File.Exists(filePath))
                        return null;

                    string extension = Path.GetExtension(filePath).ToLower();
                    if (!SupportedExtensions.Contains(extension))
                        return null;

                    using (var file = TagLib.File.Create(filePath))
                    {
                        if (file == null)
                            return null;

                        var track = new Track
                        {
                            FilePath = filePath,
                            Title = file.Tag.Title ?? Path.GetFileNameWithoutExtension(filePath),
                            Artist = file.Tag.FirstPerformer ?? "Unknown Artist",
                            Album = file.Tag.Album ?? "Unknown Album",
                            Duration = file.Properties.Duration
                        };

                        // Extract album art if available
                        if (file.Tag.Pictures?.Length > 0)
                        {
                            try
                            {
                                track.AlbumArt = file.Tag.Pictures[0].Data.Data;
                            }
                            catch
                            {
                                // Ignore if album art extraction fails
                            }
                        }

                        return track;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error reading tags from {filePath}: {ex.Message}");
                    return null;
                }
            });
        }
    }
}
