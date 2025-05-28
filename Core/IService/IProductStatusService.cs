using Core.Dto;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IService
{
    public interface IProductStatusService
    { 
       Task<List<ProductStatusDto>> GetAll();
        Task<ProductStatusDto> GetById(int id);

    }
}
