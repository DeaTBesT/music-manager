using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicManager.Models;
using MusicManager.Services;

namespace MusicManager.ViewModels
{
    /// <summary>
    /// ViewModel for audio playback control
    /// </summary>
    public partial class PlayerViewModel : ObservableObject
    {
        private readonly IAudioPlaybackService _audioService;
        private readonly List<Track> _playlist = new();
        private int _currentTrackIndex = -1;

        [ObservableProperty]
        private Track? currentTrack;

        [ObservableProperty]
        private string currentTitle = string.Empty;

        [ObservableProperty]
        private string currentArtist = string.Empty;

        [ObservableProperty]
        private string currentAlbum = string.Empty;

        [ObservableProperty]
        private TimeSpan currentPosition;

        [ObservableProperty]
        private TimeSpan duration;

        [ObservableProperty]
        private double volume = 0.7;

        [ObservableProperty]
        private bool isPlaying;

        [ObservableProperty]
        private string formattedPosition = "00:00";

        [ObservableProperty]
        private string formattedDuration = "00:00";

        public PlayerViewModel(IAudioPlaybackService audioService)
        {
            _audioService = audioService;
            _audioService.PlaybackStateChanged += AudioService_PlaybackStateChanged;
            _audioService.PositionChanged += AudioService_PositionChanged;
            _audioService.VolumeChanged += AudioService_VolumeChanged;

            Volume = _audioService.Volume;
        }

        private void AudioService_PlaybackStateChanged(object? sender, PlaybackStateChangedEventArgs e)
        {
            IsPlaying = e.NewState == PlaybackState.Playing;
            CurrentTrack = e.CurrentTrack;
        }

        private void AudioService_PositionChanged(object? sender, PositionChangedEventArgs e)
        {
            CurrentPosition = e.Position;
            Duration = e.Duration;

            FormattedPosition = FormatTime(e.Position);
            FormattedDuration = FormatTime(e.Duration);
        }

        private void AudioService_VolumeChanged(object? sender, VolumeChangedEventArgs e)
        {
            Volume = e.Volume;
        }

        public void SetPlaylist(List<Track> playlist)
        {
            _playlist.Clear();
            _playlist.AddRange(playlist);
            _currentTrackIndex = -1;
        }

        [RelayCommand]
        public async Task PlayTrack(Track? track)
        {
            if (track == null)
                return;

            _currentTrackIndex = _playlist.IndexOf(track);

            if (_currentTrackIndex >= 0)
            {
                // update displayed info immediately
                CurrentTitle = track.Title;
                CurrentArtist = track.Artist;
                CurrentAlbum = track.Album;

                await _audioService.PlayAsync(track);
            }
        }

        [RelayCommand]
        public async Task PlayPause()
        {
            if (IsPlaying)
            {
                await _audioService.PauseAsync();
            }
            else if (CurrentTrack != null)
            {
                // Start current track from beginning
                await _audioService.PlayAsync(CurrentTrack);
            }
            else if (_playlist.Count > 0)
            {
                await PlayTrackCommand.ExecuteAsync(_playlist[0]);
            }
        }

        [RelayCommand]
        public async Task Stop()
        {
            await _audioService.StopAsync();
            _currentTrackIndex = -1;
        }

        [RelayCommand]
        public async Task Next()
        {
            if (_playlist.Count == 0)
                return;

            // Ensure current index is valid; try to infer from CurrentTrack if necessary
            if (_currentTrackIndex < 0)
            {
                if (CurrentTrack != null)
                {
                    _currentTrackIndex = _playlist.IndexOf(CurrentTrack);
                }
                if (_currentTrackIndex < 0)
                    _currentTrackIndex = 0;
            }

            _currentTrackIndex = (_currentTrackIndex + 1) % _playlist.Count;
            var next = _playlist[_currentTrackIndex];
            CurrentTitle = next.Title;
            CurrentArtist = next.Artist;
            CurrentAlbum = next.Album;
            await _audioService.PlayAsync(next);
        }

        [RelayCommand]
        public async Task Previous()
        {
            if (_playlist.Count == 0)
                return;

            // Ensure current index is valid; try to infer from CurrentTrack if necessary
            if (_currentTrackIndex < 0)
            {
                if (CurrentTrack != null)
                {
                    _currentTrackIndex = _playlist.IndexOf(CurrentTrack);
                }
                if (_currentTrackIndex < 0)
                    _currentTrackIndex = 0;
            }

            if (_currentTrackIndex <= 0)
            {
                _currentTrackIndex = _playlist.Count - 1;
            }
            else
            {
                _currentTrackIndex--;
            }

            var prev = _playlist[_currentTrackIndex];
            CurrentTitle = prev.Title;
            CurrentArtist = prev.Artist;
            CurrentAlbum = prev.Album;
            await _audioService.PlayAsync(prev);
        }

        [RelayCommand]
        public async Task Seek(double positionPercentage)
        {
            if (Duration.TotalSeconds > 0)
            {
                TimeSpan newPosition = TimeSpan.FromSeconds(Duration.TotalSeconds * positionPercentage);
                await _audioService.SetPositionAsync(newPosition);
            }
        }

        partial void OnVolumeChanged(double value)
        {
            _audioService.Volume = value;
        }

        private string FormatTime(TimeSpan time)
        {
            return $"{(int)time.TotalMinutes:D2}:{time.Seconds:D2}";
        }

        public void Cleanup()
        {
            _audioService.PlaybackStateChanged -= AudioService_PlaybackStateChanged;
            _audioService.PositionChanged -= AudioService_PositionChanged;
            _audioService.VolumeChanged -= AudioService_VolumeChanged;
        }

        partial void OnCurrentTrackChanged(Track? value)
        {
            if (value != null)
            {
                CurrentTitle = value.Title;
                CurrentArtist = value.Artist;
                CurrentAlbum = value.Album;
            }
            else
            {
                CurrentTitle = string.Empty;
                CurrentArtist = string.Empty;
                CurrentAlbum = string.Empty;
            }
        }
    }
}
