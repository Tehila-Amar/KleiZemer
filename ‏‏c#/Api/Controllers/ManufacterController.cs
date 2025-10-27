using Core.Dto;
using Core.Entities;
using Core.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufacterController : ControllerBase
    {

        private readonly IManufacturerService _service;
        public ManufacterController(IManufacturerService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<ManufacturerDto>> GetAll()
        {
            return await _service.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ManufacturerDto> GetById(int id)
        {
            return await _service.GetById(id);
        }

    }
}
