using Core.Dto;
using Core.Entities;
using Core.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<ProductDto>> GetAll()
        {
            return await _service.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<ProductDto?> GetById(int id)
        {
            return await _service.GetById(id);
        }

        [HttpGet("ByCategory/{id}")]
        public async Task<List<ProductDto?>> GetByCategoryId(int id)
        {
            return await _service.GetByCategoryId(id);
        }
        [HttpGet("filter")]
        public async Task<ActionResult<List<ProductDto>>> FilterProducts(
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? productStatusId,
        [FromQuery] int? manufacturerId)
        {
            var products = await _service.FilterProducts(minPrice, maxPrice, productStatusId, manufacturerId);
            return Ok(products);
        }
        [Authorize]
        [HttpPost]
        public async Task<int> Add(ProductDto p)
        {
            return await _service.Add(p);
        }
        [Authorize]
        [HttpPut]
        public async Task<int> Updata(ProductDto p)
        {
            return await _service.Update(p);
        }
        [Authorize]
        [HttpDelete]
        public async Task<int> Delete(int id)
        {
            return await _service.Delete(id);
        }
        [Authorize]
        [HttpPost("add-with-image")]
        public async Task<IActionResult> AddWithImage([FromForm] ProductDto productDto, IFormFile? image)
        {
            if (image != null && image.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                productDto.ImagePath = Path.Combine("images", fileName).Replace("\\", "/");
            }

            var newProductId = await _service.Add(productDto);
            return Ok(newProductId);
        }

    }
}
