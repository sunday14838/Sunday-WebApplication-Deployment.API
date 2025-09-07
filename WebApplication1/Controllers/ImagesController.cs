using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.Domain;
using WebApplication1.Models.DTO;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto imageUploadRequestDto)
        {

            ValidateFileUpload(imageUploadRequestDto);

            if (ModelState.IsValid)
            {
                var ImageDomainModel = new Image
                {
                    File = imageUploadRequestDto.File,
                    FileName = imageUploadRequestDto.FileName,
                    FileDescription = imageUploadRequestDto.FileDescription,
                    FileExtension = Path.GetExtension(imageUploadRequestDto.File.FileName),
                    FileSizeInBytes = imageUploadRequestDto.File.Length
                };

               await imageRepository.Upload(ImageDomainModel);
               return Ok(ImageDomainModel);
            }
            return BadRequest(ModelState); 
        }


        private void ValidateFileUpload(ImageUploadRequestDto imageUploadRequestDto)
        {
            var allowedExtensions = new String[] { ".jpg", ".png", ".jpeg" };

            if (allowedExtensions.Contains(Path.GetExtension(imageUploadRequestDto.File.FileName)) == false )
            {
                ModelState.AddModelError("file", "Unsupported file extention");
            }

            if (imageUploadRequestDto.File.Length > 10485760)
            {
                ModelState.AddModelError("file", "file is more than 10Mb");
            }
        }

    }
}
