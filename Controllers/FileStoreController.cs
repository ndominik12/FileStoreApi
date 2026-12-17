using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly IStore _store;

        public FileStoreController(IStore store)
        {
            _store = store;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Up(IFormFile file)
        {
            var up = await _store.UploadAsync(file);
            if (up is null)
            {
                return StatusCode(404, up);
            }
            return StatusCode(201, up);
        }
        [HttpGet("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _store.DownloadAsync(id);

            if (download is not Models.File file)
            {
                return StatusCode(404, new { message = download });
            }

            return File(file.FileData!, file.ContentType!, file.FileName);
        }   
    }
}