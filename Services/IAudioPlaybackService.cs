using MusicManager.Models;

namespace MusicManager.Services
{
    /// <summary>
    /// Interface for audio playback functionality
    /// </summary>
    public interface IAudioPlaybackService : IDisposable
    {
        event EventHandler<PlaybackStateChangedEventArgs>? PlaybackStateChanged;
        event EventHandler<PositionChangedEventArgs>? PositionChanged;
        event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

        PlaybackState CurrentState { get; }
        Track? CurrentTrack { get; }
        TimeSpan CurrentPosition { get; }
        TimeSpan Duration { get; }
        double Volume { get; set; }

        Task PlayAsync(Track track);
        Task PauseAsync();
        Task ResumeAsync();
        Task StopAsync();
        Task SetPositionAsync(TimeSpan position);
        Task<double[]> GetCurrentAudioLevelsAsync();
    }

    public enum PlaybackState
    {
        Stopped,
        Playing,
        Paused
    }

    public class PlaybackStateChangedEventArgs : EventArgs
    {
        public PlaybackState OldState { get; set; }
        public PlaybackState NewState { get; set; }
        public Track? CurrentTrack { get; set; }
    }

    public class PositionChangedEventArgs : EventArgs
    {
        public TimeSpan Position { get; set; }
        public TimeSpan Duration { get; set; }
    }

    public class VolumeChangedEventArgs : EventArgs
    {
        public double Volume { get; set; }
    }
}
