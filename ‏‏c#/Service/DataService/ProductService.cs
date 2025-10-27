using AutoMapper;
using Core.Dto;
using Core.Entities;
using Core.IRepository;
using Core.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.DataService
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ProductDto>> GetByCategoryId(int categoryId)
        {
            var products = await _repository.GetByCategoryId(categoryId);
            return _mapper.Map<List<ProductDto>>(products);
        }
        public async Task<int> Add(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            return await _repository.Add(product);
        }

        public async Task<int> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<List<ProductDto>> GetAll()
        {
            var products = await _repository.GetAll();
            return _mapper.Map<List<ProductDto>>(products);
        }

        public async Task<ProductDto> GetById(int id)
        {
            var product = await _repository.GetById(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<List<ProductDto>> FilterProducts(
         decimal? minPrice = null,
         decimal? maxPrice = null,
         int? productStatusId = null,
         int? manufacturerId = null)
        {
            var products = await _repository.FilterProducts(minPrice, maxPrice, productStatusId, manufacturerId);
            return _mapper.Map<List<ProductDto>>(products);
        }

        public async Task<int> Update(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            return await _repository.Update(product);
        }
    }
}
