using MusicManager.Models;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media;

namespace MusicManager.Services
{
    /// <summary>
    /// Audio playback service using WPF MediaElement
    /// </summary>
    public class AudioPlaybackService : IAudioPlaybackService
    {
        private MediaElement? _mediaElement;
        private DispatcherTimer? _positionTimer;
        private PlaybackState _currentState = PlaybackState.Stopped;
        private Track? _currentTrack;
        private double[] _audioLevels = new double[50];
        private Random _random = new Random();

        public event EventHandler<PlaybackStateChangedEventArgs>? PlaybackStateChanged;
        public event EventHandler<PositionChangedEventArgs>? PositionChanged;
        public event EventHandler<VolumeChangedEventArgs>? VolumeChanged;

        public PlaybackState CurrentState => _currentState;
        public Track? CurrentTrack => _currentTrack;

        public TimeSpan CurrentPosition
        {
            get => _mediaElement?.Position ?? TimeSpan.Zero;
        }

        public TimeSpan Duration
        {
            get => _mediaElement?.NaturalDuration.TimeSpan ?? TimeSpan.Zero;
        }

        public double Volume
        {
            get => _mediaElement?.Volume ?? 0.5;
            set
            {
                if (_mediaElement != null)
                {
                    _mediaElement.Volume = Math.Clamp(value, 0, 1);
                    VolumeChanged?.Invoke(this, new VolumeChangedEventArgs { Volume = value });
                }
            }
        }

        public AudioPlaybackService()
        {
            InitializeMediaElement();
            InitializePositionTimer();
        }

        private void InitializeMediaElement()
        {
            _mediaElement = new MediaElement();
            _mediaElement.LoadedBehavior = MediaState.Manual;
            _mediaElement.UnloadedBehavior = MediaState.Manual;
            _mediaElement.MediaOpened += MediaElement_MediaOpened;
            _mediaElement.MediaEnded += MediaElement_MediaEnded;
            _mediaElement.MediaFailed += MediaElement_MediaFailed;
        }

        private void InitializePositionTimer()
        {
            _positionTimer = new DispatcherTimer();
            _positionTimer.Interval = TimeSpan.FromMilliseconds(100);
            _positionTimer.Tick += PositionTimer_Tick;
        }

        private void PositionTimer_Tick(object? sender, EventArgs e)
        {
            if (_mediaElement?.NaturalDuration.HasTimeSpan == true)
            {
                PositionChanged?.Invoke(this, new PositionChangedEventArgs
                {
                    Position = _mediaElement.Position,
                    Duration = _mediaElement.NaturalDuration.TimeSpan
                });

                // Update audio levels for visualization
                UpdateAudioLevels();
            }
        }

        private void UpdateAudioLevels()
        {
            // Simulate audio levels based on playback progress
            if (_mediaElement?.NaturalDuration.HasTimeSpan == true)
            {
                double progress = _mediaElement.Position.TotalMilliseconds / _mediaElement.NaturalDuration.TimeSpan.TotalMilliseconds;
                
                for (int i = 0; i < _audioLevels.Length; i++)
                {
                    // Create a sine wave effect with damping
                    double phase = (progress + i * 0.1) * Math.PI * 2;
                    double level = (Math.Sin(phase) + 1) / 2 * Volume;
                    
                    // Smoothly move towards target level
                    _audioLevels[i] = _audioLevels[i] * 0.7 + level * 0.3;
                    _audioLevels[i] = Math.Max(0, Math.Min(1, _audioLevels[i]));
                }
            }
        }

        private void MediaElement_MediaOpened(object? sender, RoutedEventArgs e)
        {
            _positionTimer?.Start();
        }

        private void MediaElement_MediaEnded(object? sender, RoutedEventArgs e)
        {
            _positionTimer?.Stop();
            ChangePlaybackState(PlaybackState.Stopped);
        }

        private void MediaElement_MediaFailed(object? sender, ExceptionRoutedEventArgs e)
        {
            _positionTimer?.Stop();
            ChangePlaybackState(PlaybackState.Stopped);
        }

        public Task PlayAsync(Track track)
        {
            _currentTrack = track;

            if (_mediaElement != null)
            {
                _mediaElement.Source = new Uri(track.FilePath);
                _mediaElement.Play();
                ChangePlaybackState(PlaybackState.Playing);
            }

            return Task.CompletedTask;
        }

        public Task PauseAsync()
        {
            _mediaElement?.Pause();
            ChangePlaybackState(PlaybackState.Paused);
            _positionTimer?.Stop();
            return Task.CompletedTask;
        }

        public Task ResumeAsync()
        {
            _mediaElement?.Play();
            ChangePlaybackState(PlaybackState.Playing);
            _positionTimer?.Start();
            return Task.CompletedTask;
        }

        public Task StopAsync()
        {
            _mediaElement?.Stop();
            _positionTimer?.Stop();
            ChangePlaybackState(PlaybackState.Stopped);
            _currentTrack = null;
            return Task.CompletedTask;
        }

        public Task SetPositionAsync(TimeSpan position)
        {
            if (_mediaElement != null)
            {
                _mediaElement.Position = position;
            }
            return Task.CompletedTask;
        }

        public Task<double[]> GetCurrentAudioLevelsAsync()
        {
            return Task.FromResult(_audioLevels.ToArray());
        }

        private void ChangePlaybackState(PlaybackState newState)
        {
            if (_currentState != newState)
            {
                PlaybackStateChanged?.Invoke(this, new PlaybackStateChangedEventArgs
                {
                    OldState = _currentState,
                    NewState = newState,
                    CurrentTrack = _currentTrack
                });
                _currentState = newState;
            }
        }

        public void Dispose()
        {
            _positionTimer?.Stop();
            _mediaElement?.Close();
            _mediaElement = null;
            _positionTimer = null;
        }
    }
}
