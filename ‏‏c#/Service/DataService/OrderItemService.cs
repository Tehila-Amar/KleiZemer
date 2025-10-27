using AutoMapper;
using Core.Dto;
using Core.Entities;
using Core.IRepository;
using Core.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.DataService
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _repository;
        private readonly IMapper _mapper;

        public OrderItemService(IOrderItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> Add(OrderItemDto orderItemDto)
        {
            var orderItem = _mapper.Map<OrderItem>(orderItemDto);
            return await _repository.Add(orderItem);
        }

        public async Task<int> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<List<OrderItemDto>> GetAll()
        {
            var entities = await _repository.GetAll();
            return _mapper.Map<List<OrderItemDto>>(entities);
        }

        public async Task<OrderItemDto?> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            return entity == null ? null : _mapper.Map<OrderItemDto>(entity);
        }
    }
}
