using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MacroScope.Models;
using MacroScope.Services;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MacroScope.ViewModels
{
    public class ImageDownloadViewModel : INotifyPropertyChanged
    {
        private readonly IDownloadService _downloadService;
        private CancellationTokenSource? _cancellationTokenSource;
        private string _url = string.Empty;
        private BitmapSource? _image;
        private DownloadState _state;
        private double _progress;
        private string _statusMessage = string.Empty;

        public ImageDownloadViewModel(IDownloadService downloadService)
        {
            _downloadService = downloadService;
            StartCommand = new RelayCommand(async _ => await StartDownloadAsync(), _ => CanStart());
            StopCommand = new RelayCommand(_ => StopDownload(), _ => CanStop());
        }

        public string Url
        {
            get => _url;
            set => SetProperty(ref _url, value);
        }

        public BitmapSource? Image
        {
            get => _image;
            set => SetProperty(ref _image, value);
        }

        public DownloadState State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        public double Progress
        {
            get => _progress;
            set => SetProperty(ref _progress, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand StartCommand { get; }
        public ICommand StopCommand { get; }

        private bool CanStart() => State != DownloadState.Downloading && !string.IsNullOrWhiteSpace(Url);

        private bool CanStop() => State == DownloadState.Downloading;

        private async Task StartDownloadAsync()
        {
            if (string.IsNullOrWhiteSpace(Url))
                return;

            State = DownloadState.Downloading;
            Progress = 0;
            StatusMessage = "Загрузка...";
            Image = null;

            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                var progress = new Progress<double>(value => Progress = value);

                Image = await _downloadService.DownloadImageAsync(
                    Url,
                    progress,
                    _cancellationTokenSource.Token);

                State = DownloadState.Completed;
                StatusMessage = "Загружено";
            }
            catch (OperationCanceledException)
            {
                State = DownloadState.Cancelled;
                StatusMessage = "Отменено";
            }
            catch (Exception ex)
            {
                State = DownloadState.Error;
                StatusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void StopDownload()
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource.Cancel();
            }
        }

        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void RaiseCanExecuteChanged()
        {
            if (StartCommand is RelayCommand rc1)
                CommandManager.InvalidateRequerySuggested();
            if (StopCommand is RelayCommand rc2)
                CommandManager.InvalidateRequerySuggested();
        }
    }
}
