namespace FileStoreApi.Services.Interfaces
{
    public interface IStore
    {
        Task<object> UploadAsync(IFormFile IFormFile);
        Task<object> DownloadAsync(Guid id);
    }
}
