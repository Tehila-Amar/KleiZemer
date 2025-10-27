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
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<List<CategoryDto>> GetAll()
        {
            var category=await _repository.GetAll();
           return _mapper.Map<List<CategoryDto>>(category);
        }
        public async Task<CategoryDto> GetById(int id)
        {
            var category = await _repository.GetById(id);
            return _mapper.Map<CategoryDto>(category);
        }
    }
}
