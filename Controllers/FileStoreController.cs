using FileStoreApi.Services.Interfaces;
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

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _store.GetAllAsync());
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, IFormFile file)
        {
            var eredmeny = await _store.UpdateAsync(id, file);

            if (eredmeny is null)
            {
                return NotFound(new { message = "Nincs találat" });
            }

            return Ok(new { message = eredmeny });
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var eredmeny = await _store.DeleteAsync(id);

            if (eredmeny is null)
            {
                return NotFound(new { message = "Nincs találat" });
            }

            return Ok(new { message = eredmeny });
        }
    }
}