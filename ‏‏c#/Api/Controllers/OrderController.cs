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
    public class OrderController : ControllerBase
    {

        private readonly IOrderService _service;
        public OrderController(IOrderService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<OrderDto>> GetAll()
        {
            return await _service.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<OrderDto?> GetById(int id)
        {
            return await _service.GetById(id);
        }

        [Authorize]
        [HttpPost]
        public async Task<OrderDto> Add(OrderDto order)
        {
            return await _service.Add(order);
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<int> Updata(OrderDto order)
        {
            return await _service.Update(order);
        }
        [Authorize]
        [HttpDelete]
        public async Task<int> Delete(int id)
        {
            return await _service.Delete(id);
        }
    }
}
