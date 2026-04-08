using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace MacroScope.Services
{
    public interface IDownloadService
    {
        Task<BitmapSource> DownloadImageAsync(string url, IProgress<double> progress, CancellationToken cancellationToken);
    }
}

