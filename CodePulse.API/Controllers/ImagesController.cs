using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;
        public ImagesController(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        // GET: https://localhost:7291/api/Images
        [HttpGet]
        public async Task<IActionResult> GetAllImages()
        {
            // call image reporitory to get all the images
            var images = await _imageRepository.GetAllAsync();

            // Convert Domain Model to DTO
            var response = new List<BlogImageDto>();    
            foreach (var image in images)
            {
                response.Add(new BlogImageDto
                {
                    Id = image.Id,
                    Title = image.Title,
                    FileName = image.FileName,
                    FileExtension = image.FileExtension,
                    Url = image.Url,
                    DateCreated = image.DateCreated
                });
            }
            return Ok(response);
        }

        // POST: https://localhost:7291/api/Images
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromForm] string fileName, [FromForm] string title)
        {
            VaidateFileUpload(file);

            if (ModelState.IsValid)
            {
                // continue with file upload
                // Convert 
                var blogImage = new BlogImage
                {
                    FileName = fileName,
                    FileExtension = Path.GetExtension(file.FileName).ToLower(),
                    Title = title,
                    DateCreated = DateTime.UtcNow
                };

                blogImage = await _imageRepository.Upload(file, blogImage);

                // Convert Domain Model to DTO
                var response = new BlogImageDto
                {
                    Id = blogImage.Id,
                    Title = blogImage.Title,
                    FileName = blogImage.FileName,
                    FileExtension = blogImage.FileExtension,
                    Url = blogImage.Url,
                    DateCreated = blogImage.DateCreated
                };

                return Ok(response);
            }

            return BadRequest(ModelState);
        }

        private void VaidateFileUpload(IFormFile file)
        {
            var allowedExtensions = new string[] { ".jpg", ".jpeg", ".png", ".gif" };

            if(!allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLower()))
            {
                ModelState.AddModelError("file", "Invalid file type. Only JPG, JPEG, PNG, and GIF files are allowed.");
            }

            if (file.Length > 10 * 1024 * 1024) // 10 MB limit
            {
                ModelState.AddModelError("file", "File size exceeds the 10 MB limit.");
            }
        }
    }
}
