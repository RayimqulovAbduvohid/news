using Microsoft.AspNetCore.Mvc;
using news.News.Application.DTOs;
using news.News.Application.Services;
using news.News.Domain.Entities;
using news.News.Domain.Interfaces;

namespace news.News.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly INewRepository _repository;
        private readonly MinioService _minioService;

        public NewsController(INewRepository repository, MinioService minioService)
        {
            _repository = repository;
            _minioService = minioService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var all = await _repository.GetAllAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var news = await _repository.GetByIdAsync(id);
            if (news == null) return NotFound();
            return Ok(news);
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateNewsRequest dto)
        {
            var imageUrl = dto.Image is not null
                ? await _minioService.UploadImageAsync(dto.Image)
                : null;

            var entity = new New
            {
                Title = dto.Title,
                Content = dto.Content,
                ImageUrl = imageUrl,
                Hashtags = dto.Hashtags 
            };

            await _repository.AddAsync(entity);
            return Ok(entity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] New updated)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Title = updated.Title;
            existing.Content = updated.Content;

            await _repository.UpdateAsync(existing);
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return Ok();
        }
    }
}
