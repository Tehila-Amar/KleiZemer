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
    public class OrderItemController : ControllerBase
    {

        private readonly IOrderItemService _service;
        public OrderItemController(IOrderItemService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<OrderItemDto>> GetAll()
        {
            return await _service.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<OrderItemDto?> GetById(int id)
        {
            return await _service.GetById(id);
        }
        [Authorize]
        [HttpPost]
        public async Task<int> Add(OrderItemDto order)
        {
            return await _service.Add(order);
        }
        [Authorize]
        [HttpDelete]
        public async Task<int> Delete(int id)
        {
            return await _service.Delete(id);
        }

    }
}
