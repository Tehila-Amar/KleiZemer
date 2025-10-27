using Core.Dto;
using Core.Entities;
using Core.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductStatusController : ControllerBase
    {

        private readonly IProductStatusService _service;
        public ProductStatusController(IProductStatusService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<ProductStatusDto>> GetAll()
        {
            return await _service.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<ProductStatusDto> GetById(int id)
        {
            return await _service.GetById(id);
        }
    }
}
