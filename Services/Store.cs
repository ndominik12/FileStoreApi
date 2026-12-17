using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;
using File = FileStoreApi.Models.File;

namespace FileStoreApi.Services
{
    public class Store : IStore
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _memoryStream;

        public Store(FilestoreContext context, MemoryStream memoryStream)
        {
            _context = context;
            _memoryStream = memoryStream;
        }

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if (file == null)
                {
                    return "Nincs találat";
                }

                return file;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                await formFile.CopyToAsync(_memoryStream);

                var file = new Models.File
                {
                    Id = Guid.NewGuid(),
                    FileData = _memoryStream.ToArray(),
                    FileName = formFile.FileName,
                    ContentType = formFile.ContentType,
                    RegTime = DateTime.Now
                };

                await _context.Files.AddAsync(file);
                await _context.SaveChangesAsync();

                return "Sikeres mentés";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}