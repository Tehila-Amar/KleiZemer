using AutoMapper;
using Core.Dto;
using Core.Entities;
using Core.IRepository;
using Core.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.DataService
{
    public class ProductStatusService:IProductStatusService
    {
        private readonly IProductStatusRepository _repository;
        private readonly IMapper _mapper;
        public ProductStatusService(IProductStatusRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductStatusDto>> GetAll()
        {
            return _mapper.Map<List<ProductStatusDto>>(await _repository.GetAll());
        }
        public async Task<ProductStatusDto> GetById(int id)
        {
            return _mapper.Map<ProductStatusDto>(await _repository.GetById(id));
        }

    }
}
