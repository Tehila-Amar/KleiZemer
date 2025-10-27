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
    public class ManufacturerService:IManufacturerService
    {
        private readonly IManufacturerRepository _repository;

        private readonly IMapper _mapper;
        public ManufacturerService(IManufacturerRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<List<ManufacturerDto>> GetAll()
        {
            return _mapper.Map<List<ManufacturerDto>>(await _repository.GetAll());
        }
        public async Task<ManufacturerDto> GetById(int id)
        {
            return _mapper.Map<ManufacturerDto>(await _repository.GetById(id));
        }
    }
}
