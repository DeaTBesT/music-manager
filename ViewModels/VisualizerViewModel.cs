using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MusicManager.Services;

namespace MusicManager.ViewModels
{
    /// <summary>
    /// ViewModel for audio visualization
    /// </summary>
    public partial class VisualizerViewModel : ObservableObject
    {
        private readonly IAudioPlaybackService _audioService;
        private DispatcherTimer? _visualizerTimer;
        private double[] _audioLevels = new double[50];
        private double[] _displayLevels = new double[50];

        [ObservableProperty]
        private WriteableBitmap? visualizerBitmap;

        [ObservableProperty]
        private double[] barHeights = new double[50];

        public VisualizerViewModel(IAudioPlaybackService audioService)
        {
            _audioService = audioService;
            _audioService.PlaybackStateChanged += AudioService_PlaybackStateChanged;

            InitializeVisualizer();
        }

        private void InitializeVisualizer()
        {
            VisualizerBitmap = new WriteableBitmap(
                800,
                200,
                96,
                96,
                System.Windows.Media.PixelFormats.Bgra32,
                null
            );

            _visualizerTimer = new DispatcherTimer();
            _visualizerTimer.Interval = TimeSpan.FromMilliseconds(50);
            _visualizerTimer.Tick += VisualizerTimer_Tick;
        }

        private void AudioService_PlaybackStateChanged(object? sender, PlaybackStateChangedEventArgs e)
        {
            if (e.NewState == PlaybackState.Playing)
            {
                _visualizerTimer?.Start();
            }
            else
            {
                _visualizerTimer?.Stop();
                ClearVisualizer();
            }
        }

        private async void VisualizerTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                _audioLevels = await _audioService.GetCurrentAudioLevelsAsync();

                // Smooth transition to new levels
                for (int i = 0; i < _displayLevels.Length; i++)
                {
                    _displayLevels[i] = _displayLevels[i] * 0.6 + _audioLevels[i] * 0.4;
                }

                UpdateVisualizerBitmap();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating visualizer: {ex.Message}");
            }
        }

        private void UpdateVisualizerBitmap()
        {
            if (VisualizerBitmap == null)
                return;

            int width = VisualizerBitmap.PixelWidth;
            int height = VisualizerBitmap.PixelHeight;
            int barCount = _displayLevels.Length;
            int barWidth = Math.Max(1, width / barCount);
            int spacing = Math.Max(0, (width - (barCount * barWidth)) / (barCount + 1));

            VisualizerBitmap.Lock();

            try
            {
                unsafe
                {
                    byte* pBack = (byte*)VisualizerBitmap.BackBuffer;
                    int stride = VisualizerBitmap.BackBufferStride;

                    // Clear buffer
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            int pixelOffset = y * stride + x * 4;
                            pBack[pixelOffset] = 20;      // B
                            pBack[pixelOffset + 1] = 20;  // G
                            pBack[pixelOffset + 2] = 20;  // R
                            pBack[pixelOffset + 3] = 255; // A
                        }
                    }

                    // Draw bars
                    for (int barIndex = 0; barIndex < barCount; barIndex++)
                    {
                        double level = _displayLevels[barIndex];
                        int barHeight = (int)(level * height);
                        int startX = spacing + barIndex * (barWidth + spacing);

                        // Get color based on level (green to red gradient)
                        byte red = (byte)(level * 255);
                        byte green = (byte)((1 - level) * 255);
                        byte blue = 0;

                        // Draw bar from bottom up
                        for (int y = height - barHeight; y < height; y++)
                        {
                            for (int x = startX; x < startX + barWidth && x < width; x++)
                            {
                                int pixelOffset = y * stride + x * 4;
                                pBack[pixelOffset] = blue;
                                pBack[pixelOffset + 1] = green;
                                pBack[pixelOffset + 2] = red;
                                pBack[pixelOffset + 3] = 255;
                            }
                        }
                    }
                }
            }
            finally
            {
                VisualizerBitmap.AddDirtyRect(new System.Windows.Int32Rect(0, 0, width, height));
                VisualizerBitmap.Unlock();
            }
        }

        private void ClearVisualizer()
        {
            if (VisualizerBitmap == null)
                return;

            Array.Clear(_displayLevels, 0, _displayLevels.Length);
            UpdateVisualizerBitmap();
        }

        public void Cleanup()
        {
            _visualizerTimer?.Stop();
            _audioService.PlaybackStateChanged -= AudioService_PlaybackStateChanged;
        }
    }
}
