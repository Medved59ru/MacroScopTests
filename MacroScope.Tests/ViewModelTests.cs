//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Media.Imaging;
//using MacroScope.Models;
//using MacroScope.Services;
//using MacroScope.ViewModels;
//using Moq;
//using Xunit;

//namespace MacroScope.Tests
//{
//    public class ImageDownloadViewModelTests
//    {
//        private readonly Mock<IDownloadService> _mockService;
//        private readonly ImageDownloadViewModel _viewModel;

//        public ImageDownloadViewModelTests()
//        {
//            _mockService = new Mock<IDownloadService>();
//            // Настраиваем мок: когда вызывается DownloadImageAsync, возвращаем пустую картинку
//            _mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
//                        .ReturnsAsync(new BitmapImage());

//            _viewModel = new ImageDownloadViewModel(_mockService.Object);
//        }

//        [Fact]
//        public void StartCommand_WithEmptyUrl_DoesNotExecute()
//        {
//            // Arrange
//            _viewModel.Url = "";

//            // Act
//            _viewModel.StartCommand.Execute(null);

//            // Assert
//            // Убеждаемся, что сервис НЕ был вызван, так как URL пустой
//            _mockService.Verify(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Never);
//            Assert.Equal(DownloadState.Idle, _viewModel.State);
//        }

//        [Fact]
//        public async Task StartCommand_WithValidUrl_CallsService()
//        {
//            // Arrange
//            _viewModel.Url = "https://test.com/image.jpg";

//            // Act
//            _viewModel.StartCommand.Execute(null);

//            // Ждем завершения асинхронной операции в фоне
//            await Task.Delay(100);

//            // Assert
//            // Проверяем, что метод скачивания был вызван ровно 1 раз
//            _mockService.Verify(x => x.DownloadImageAsync("https://test.com/image.jpg", It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Once);
//        }

//        [Fact]
//        public void StopCommand_CancelsDownload()
//        {
//            // Arrange
//            _viewModel.Url = "https://test.com/image.jpg";
//            // Имитируем, что мы уже начали скачивать (меняем состояние вручную для теста)
//            // В реальном приложении это происходит при вызове Start
//            _viewModel.GetType().GetField("_cancellationTokenSource", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//                      .SetValue(_viewModel, new CancellationTokenSource());

//            // Hack: меняем State, чтобы кнопка Stop стала активной
//            // Обычно StartCommand сам меняет State, но здесь проверяем логику Stop
//            _viewModel.State = DownloadState.Downloading;

//            // Act
//            _viewModel.StopCommand.Execute(null);

//            // Assert
//            // Проверяем, что токен отмены был запрошен
//            var tokenSource = (CancellationTokenSource)_viewModel.GetType().GetField("_cancellationTokenSource", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_viewModel);
//            Assert.True(tokenSource.IsCancellationRequested);
//        }
//    }

//    public class MainViewModelTests
//    {
//        [Fact]
//        public void Constructor_InitializesThreeDownloaders()
//        {
//            // Arrange
//            var mockService = new Mock<IDownloadService>();

//            // Act
//            var mainViewModel = new MainViewModel(mockService.Object);

//            // Assert
//            Assert.NotNull(mainViewModel.Downloaders);
//            Assert.Equal(3, mainViewModel.Downloaders.Length);
//        }

//        [Fact]
//        public void LoadAllCommand_WithValidUrls_CallsStartOnAll()
//        {
//            // Arrange
//            var mockService = new Mock<IDownloadService>();
//            mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
//                       .ReturnsAsync(new BitmapImage());

//            var mainViewModel = new MainViewModel(mockService.Object);

//            // Заполняем URL во всех трех
//            foreach (var downloader in mainViewModel.Downloaders)
//            {
//                downloader.Url = "https://test.com/img.jpg";
//            }

//            // Act
//            mainViewModel.LoadAllCommand.Execute(null);

//            // Assert
//            // Ждем выполнения асинхронных задач
//            Task.Delay(200).Wait();

//            // Проверяем, что сервис вызвался 3 раза (по разу для каждого)
//            mockService.Verify(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
//        }

//        [Fact]
//        public async Task Progress_Update_ShouldUpdateViewModelProperty()
//        {
//            // 1. Подготовка
//            double capturedProgressValue = 0;
//            IProgress<double> progressReporter = null;

//            // Настраиваем мок так, чтобы он сохранил ссылку на репортер прогресса, 
//            // который создаст ViewModel при нажатии кнопки Start
//            _mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
//                .Callback((string url, IProgress<double> progress, CancellationToken token) => {
//                    progressReporter = progress; // Сохраняем репортер
//                })
//                .ReturnsAsync(new BitmapImage());

//            var viewModel = new ImageDownloadViewModel(_mockService.Object);
//            viewModel.Url = "https://test.com/image.jpg";

//            // 2. Действие
//            viewModel.StartCommand.Execute(null);

//            // Даем небольшую паузу, чтобы команда запустилась
//            await Task.Delay(50);

//            // Проверяем, что репортер был получен
//            Assert.NotNull(progressReporter);

//            // Имитируем, что сервис сообщает: "Загружено 50%"
//            progressReporter.Report(50);

//            // 3. Проверка
//            // Мы ожидаем, что свойство Progress в ViewModel обновится до 50
//            Assert.Equal(50, viewModel.Progress);
//        }

//        [Fact]
//        public void OverallProgress_CalculatesAverageOfActiveDownloads()
//        {
//            // 1. Подготовка
//            var mockService = new Mock<IDownloadService>();
//            mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
//                       .ReturnsAsync(new BitmapImage());

//            var mainViewModel = new MainViewModel(mockService.Object);

//            var d1 = mainViewModel.Downloaders[0];
//            var d2 = mainViewModel.Downloaders[1];
//            var d3 = mainViewModel.Downloaders[2];

//            // Имитируем состояние "Загрузка" и задаем разные значения прогресса
//            // (В реальном коде это делает сервис, тут мы просто ставим свойства для теста)

//            // Задаем состояния и прогресс
//            // Используем рефлексию или публичные свойства, если они есть. 
//            // В вашем коде State - public, Progress - public.

//            d1.State = DownloadState.Downloading;
//            d1.Progress = 10; // 10%

//            d2.State = DownloadState.Downloading;
//            d2.Progress = 30; // 30%

//            d3.State = DownloadState.Idle; // Этот не скачивает
//            d3.Progress = 0;

//            // 2. Действие
//            // Запускаем пересчет (обычно происходит через событие PropertyChanged)
//            // Но мы можем проверить логику, если она публичная, или просто прочитать свойство.
//            // В MainViewModel пересчет происходит в Downloader_PropertyChanged.
//            // Сымитируем вызов события:
//            d1.GetType().GetMethod("OnPropertyChanged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//              .Invoke(d1, new object[] { "Progress" });

//            d2.GetType().GetMethod("OnPropertyChanged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
//              .Invoke(d2, new object[] { "Progress" });

//            // 3. Проверка
//            // (10 + 30) / 2 активных = 20
//            Assert.Equal(20, mainViewModel.OverallProgress);
//        }
//    }
//}

using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using MacroScope.Models;
using MacroScope.Services;
using MacroScope.ViewModels;
using Moq;
using Xunit;

namespace MacroScope.Tests
{
    public class ImageDownloadViewModelTests
    {
        private readonly Mock<IDownloadService> _mockService;
        private readonly ImageDownloadViewModel _viewModel;

        public ImageDownloadViewModelTests()
        {
            _mockService = new Mock<IDownloadService>();
            _mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new BitmapImage());

            _viewModel = new ImageDownloadViewModel(_mockService.Object);
        }

        [Fact]
        public void StartCommand_WithEmptyUrl_DoesNotExecute()
        {
            _viewModel.Url = "";
            _viewModel.StartCommand.Execute(null);

            _mockService.Verify(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.Equal(DownloadState.Idle, _viewModel.State);
        }

        [Fact]
        public async Task StartCommand_WithValidUrl_CallsService()
        {
            _viewModel.Url = "https://test.com/image.jpg";
            _viewModel.StartCommand.Execute(null);
            await Task.Delay(100);

            _mockService.Verify(x => x.DownloadImageAsync("https://test.com/image.jpg", It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public void StopCommand_CancelsDownload()
        {
            _viewModel.Url = "https://test.com/image.jpg";
            _viewModel.State = DownloadState.Downloading;

            // Для теста создаём токен вручную, так как в реальном коде он создаётся в StartDownloadAsync
            var cts = new CancellationTokenSource();
            typeof(ImageDownloadViewModel)
                .GetField("_cancellationTokenSource", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(_viewModel, cts);

            _viewModel.StopCommand.Execute(null);
            Assert.True(cts.IsCancellationRequested);
        }

        // ✅ Этот тест перенесён сюда, так как он тестирует ImageDownloadViewModel
        [Fact]
        public async Task Progress_Update_ShouldUpdateViewModelProperty()
        {
            IProgress<double> capturedProgress = null;
            var progressReached = new TaskCompletionSource<bool>();

            _mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
                .Callback((string url, IProgress<double> progress, CancellationToken token) =>
                {
                    capturedProgress = progress;
                })
                .ReturnsAsync(new BitmapImage());

            var viewModel = new ImageDownloadViewModel(_mockService.Object);
            viewModel.Url = "https://test.com/image.jpg";

            // Подписываемся на изменение свойства Progress
            viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ImageDownloadViewModel.Progress) && viewModel.Progress == 50)
                {
                    progressReached.TrySetResult(true);
                }
            };

            viewModel.StartCommand.Execute(null);
            await Task.Delay(50);

            Assert.NotNull(capturedProgress);
            capturedProgress.Report(50);

            // Ждём подтверждения, что свойство действительно обновилось (таймаут 1 сек)
            var completed = await Task.WhenAny(progressReached.Task, Task.Delay(1000));

            Assert.Equal(50, viewModel.Progress);
            Assert.True(completed == progressReached.Task, "Progress property was not updated in time");
        }
        public class MainViewModelTests
        {
            [Fact]
            public void Constructor_InitializesThreeDownloaders()
            {
                var mockService = new Mock<IDownloadService>();
                var mainViewModel = new MainViewModel(mockService.Object);

                Assert.NotNull(mainViewModel.Downloaders);
                Assert.Equal(3, mainViewModel.Downloaders.Length);
            }

            [Fact]
            public void LoadAllCommand_WithValidUrls_CallsStartOnAll()
            {
                var mockService = new Mock<IDownloadService>();
                mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new BitmapImage());

                var mainViewModel = new MainViewModel(mockService.Object);

                foreach (var downloader in mainViewModel.Downloaders)
                {
                    downloader.Url = "https://test.com/img.jpg";
                }

                mainViewModel.LoadAllCommand.Execute(null);
                Task.Delay(200).Wait();

                mockService.Verify(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
            }

            // ✅ Этот тест остался здесь, но создаёт свой локальный mockService
            [Fact]
            public void OverallProgress_CalculatesAverageOfActiveDownloads()
            {
                var mockService = new Mock<IDownloadService>();
                mockService.Setup(x => x.DownloadImageAsync(It.IsAny<string>(), It.IsAny<IProgress<double>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new BitmapImage());

                var mainViewModel = new MainViewModel(mockService.Object);

                var d1 = mainViewModel.Downloaders[0];
                var d2 = mainViewModel.Downloaders[1];
                var d3 = mainViewModel.Downloaders[2];

                d1.State = DownloadState.Downloading;
                d1.Progress = 10;

                d2.State = DownloadState.Downloading;
                d2.Progress = 30;

                d3.State = DownloadState.Idle;
                d3.Progress = 0;

                // Имитируем событие PropertyChanged для триггера пересчёта
                // Если в MainViewModel есть публичный метод для пересчёта - вызовите его
                // Или просто проверьте свойство, если оно вычисляется "на лету"

                // В вашем коде OverallProgress вычисляется в обработчике события,
                // поэтому для теста можно просто прочитать свойство после установки значений
                // (если логика не зависит от события)

                // Если свойство вычисляется динамически:
                var active = mainViewModel.Downloaders.Count(d => d.State == DownloadState.Downloading);
                var totalProgress = mainViewModel.Downloaders.Where(d => d.State == DownloadState.Downloading).Sum(d => d.Progress);
                var expected = active > 0 ? totalProgress / active : 0;

                Assert.Equal(expected, mainViewModel.OverallProgress);
            }
        }
    }
}