using AutoMapper;
using Core.Dto;
using Core.Entities;
using Core.IRepository;
using Core.ISecurity;
using Core.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.DataService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;

        public UserService(IUserRepository repository, IMapper mapper, ITokenService tokenService)
        {
            _repository = repository;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        public async Task<string> Register(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.PasswordHash);
            var added = await _repository.Add(user);
            return _tokenService.GenerateToken(user.Id, user.Email, user.IsAdmin);
        }

        public async Task<string?> Login(LoginDto login)
        {
            var user = await _repository.GetByEmail(login.Email);
            if (user == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
                return null;

            return _tokenService.GenerateToken(user.Id, user.Email, user.IsAdmin);
        }


        public async Task<int> Add(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            return await _repository.Add(user);
        }

        public async Task<List<UserDto>> GetAll()
        {
            var users = await _repository.GetAll();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto?> GetById(int id)
        {
            var user = await _repository.GetById(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var user = await _repository.GetByEmail(email);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

    }
}
