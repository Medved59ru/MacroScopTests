using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MacroScope.Services;
using System.Windows.Input;

namespace MacroScope.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDownloadService _downloadService;
        private double _overallProgress;

        public MainViewModel()
        {
            _downloadService = new DownloadService();

            Downloaders = new[]
            {
                new ImageDownloadViewModel(_downloadService),
                new ImageDownloadViewModel(_downloadService),
                new ImageDownloadViewModel(_downloadService)
            };

            foreach (var downloader in Downloaders)
            {
                downloader.PropertyChanged += Downloader_PropertyChanged;
            }

            LoadAllCommand = new RelayCommand(_ => LoadAllAsync(), _ => CanLoadAll());
        }
        public MainViewModel(IDownloadService downloadService)
        {
            _downloadService = downloadService; // Уберите new DownloadService() отсюда

            Downloaders = new[]
            {
            new ImageDownloadViewModel(downloadService),
            new ImageDownloadViewModel(downloadService),
            new ImageDownloadViewModel(downloadService)
        };

            foreach (var d in Downloaders)
                d.PropertyChanged += Downloader_PropertyChanged;

            LoadAllCommand = new RelayCommand(_ => LoadAllAsync(), _ => CanLoadAll());
        }



        public ImageDownloadViewModel[] Downloaders { get; }

        public double OverallProgress
        {
            get => _overallProgress;
            set => SetProperty(ref _overallProgress, value);
        }

        public ICommand LoadAllCommand { get; }

        private bool CanLoadAll()
        {
            return Downloaders.Any(d => !string.IsNullOrWhiteSpace(d.Url) &&
                                       d.State != Models.DownloadState.Downloading);
        }

        private async Task LoadAllAsync()
        {
            foreach (var downloader in Downloaders)
            {
                if (!string.IsNullOrWhiteSpace(downloader.Url) &&
                    downloader.State != Models.DownloadState.Downloading)
                {
                    if (downloader.StartCommand.CanExecute(null))
                    {
                        downloader.StartCommand.Execute(null);
                    }
                }
            }
        }

        private void Downloader_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageDownloadViewModel.State) ||
                e.PropertyName == nameof(ImageDownloadViewModel.Progress))
            {
                CalculateOverallProgress();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void CalculateOverallProgress()
        {
            var activeDownloaders = Downloaders.Where(d =>
                d.State == Models.DownloadState.Downloading).ToList();

            if (activeDownloaders.Count == 0)
            {
                OverallProgress = 0;
                return;
            }

            var totalProgress = activeDownloaders.Sum(d => d.Progress);
            OverallProgress = totalProgress / activeDownloaders.Count;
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
    }
}
