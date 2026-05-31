using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MusicManager.Models;
using MusicManager.ViewModels;

namespace MusicManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel? _viewModel;
        private bool _isSliderDragging;

        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            // DataContext is already set by App
            _viewModel = DataContext as MainViewModel;

            // Setup slider handlers
            PositionSlider.PreviewMouseLeftButtonDown += PositionSlider_PreviewMouseLeftButtonDown;
            PositionSlider.PreviewMouseLeftButtonUp += PositionSlider_PreviewMouseLeftButtonUp;
        }

        private void PositionSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isSliderDragging = true;
        }

        private void PositionSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isSliderDragging && sender is Slider slider)
            {
                _isSliderDragging = false;
                double totalSeconds = slider.Value;
                _viewModel?.PlayerViewModel.SeekCommand.Execute(totalSeconds / _viewModel.PlayerViewModel.Duration.TotalSeconds);
            }
        }


        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _viewModel?.Cleanup();
        }

        // Drag & drop and DataGrid-specific event handlers removed; per-row buttons now handle actions.
    }
}