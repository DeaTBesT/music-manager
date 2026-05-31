using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace MusicManager.Models
{
    /// <summary>
    /// Represents a playlist containing multiple tracks
    /// </summary>
    public class Playlist
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        [JsonPropertyName("Tracks")]
        public List<Track> Tracks { get; set; } = new();

        [JsonIgnore]
        public ObservableCollection<Track> TracksCopy { get; set; } = new();

        public void SyncTracksToCopy()
        {
            TracksCopy.Clear();
            foreach (var track in Tracks)
            {
                TracksCopy.Add(track);
            }
        }

        public override string ToString() => Name;

        public override bool Equals(object? obj)
        {
            if (obj is Playlist playlist)
            {
                return Id == playlist.Id;
            }
            return false;
        }

        public override int GetHashCode() => Id.GetHashCode();
    }
}
