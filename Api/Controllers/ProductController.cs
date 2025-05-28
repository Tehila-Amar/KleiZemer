using Core.Dto;
using Core.Entities;
using Core.IService;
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
        [HttpPost]
        public async Task<int> Add(ProductDto p)
        {
            return await _service.Add(p);
        }

        [HttpPut]
        public async Task<int> Updata(ProductDto p)
        {
            return await _service.Update(p);
        }
        [HttpDelete]
        public async Task<int> Delete(int id)
        {
            return await _service.Delete(id);
        }
    }
}
