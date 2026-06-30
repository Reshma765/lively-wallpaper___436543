namespace Lively.Models
{
    /// <summary>
    /// Shared contract for models that track download progress.
    /// </summary>
    public interface IDownloadable
    {
        bool IsDownloading { get; set; }
        float DownloadingProgress { get; set; }
        string DownloadingProgressText { get; set; }
    }
}
