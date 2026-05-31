using System.Text.Json.Serialization;

namespace MusicManager.Models
{
    /// <summary>
    /// Represents a single audio track
    /// </summary>
    public class Track
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Title { get; set; } = string.Empty;

        public string Artist { get; set; } = string.Empty;

        public string Album { get; set; } = string.Empty;

        public TimeSpan Duration { get; set; }

        /// <summary>
        /// Full path to the audio file
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Base64 encoded album art (optional)
        /// </summary>
        [JsonIgnore]
        public byte[]? AlbumArt { get; set; }

        /// <summary>
        /// For JSON serialization, store album art as base64
        /// </summary>
        [JsonPropertyName("AlbumArt")]
        public string? AlbumArtBase64
        {
            get => AlbumArt != null ? Convert.ToBase64String(AlbumArt) : null;
            set => AlbumArt = value != null ? Convert.FromBase64String(value) : null;
        }

        public override string ToString() => $"{Title} - {Artist}";

        public override bool Equals(object? obj)
        {
            if (obj is Track track)
            {
                return FilePath == track.FilePath;
            }
            return false;
        }

        public override int GetHashCode() => FilePath.GetHashCode();
    }
}
