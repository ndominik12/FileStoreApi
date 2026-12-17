using FileStoreApi.Models;
using FileStoreApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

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

        public async Task<object> GetAllAsync()
        {
            return await _context.Files
                .Select(f => new { f.Id, f.FileName, f.ContentType, f.RegTime })
                .ToListAsync();
        }

        public async Task<object?> UpdateAsync(Guid id, IFormFile formFile)
        {
            var file = await _context.Files.FindAsync(id);

            if (file == null)
            {
                return null;
            }

            await formFile.CopyToAsync(_memoryStream);

            file.FileData = _memoryStream.ToArray();
            file.FileName = formFile.FileName;
            file.ContentType = formFile.ContentType;

            await _context.SaveChangesAsync();

            return "Sikeres módosítás";
        }

        public async Task<object?> DeleteAsync(Guid id)
        {
            var file = await _context.Files.FindAsync(id);

            if (file == null)
            {
                return null;
            }

            _context.Files.Remove(file);
            await _context.SaveChangesAsync();

            return "Sikeres törlés";
        }
    }
}