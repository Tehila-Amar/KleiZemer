using AutoMapper;
using Core.Dto;
using Core.Entities;
using Core.IRepository;
using Core.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.DataService
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OrderDto> Add(OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);
            var savedOrder = await _repository.Add(order);
            return _mapper.Map<OrderDto>(savedOrder);
        }


        public async Task<int> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<List<OrderDto>> GetAll()
        {
            var orders = await _repository.GetAll();
            return _mapper.Map<List<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetById(int id)
        {
            var order = await _repository.GetById(id);
            return _mapper.Map<OrderDto?>(order);
        }

        public async Task<int> Update(OrderDto orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);
            return await _repository.Update(order);
        }
    }
}
