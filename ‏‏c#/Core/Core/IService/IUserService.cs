using Core.Dto;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.IService
{
    public interface IUserService
    {
        Task<string> Register(UserDto userDto);
        Task<string?> Login(LoginDto login);
        Task<int> Add(UserDto userDto);
        Task<List<UserDto>> GetAll();
        Task<UserDto?> GetById(int id);
        Task<UserDto?> GetByEmail(string email);

    }
}
