using Core.Dto;
using Core.Entities;
using Core.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        public UserController(IUserService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<List<UserDto>> GetAll()
        {
            return await _service.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<UserDto?> GetById(int id)
        {
            return await _service.GetById(id);
        }
        [HttpPost]
        public async Task<int> Add(UserDto user)
        {
            return await _service.Add(user);
        }

        [HttpPost("/register")]
        public async Task<IActionResult> Register([FromBody] UserDto userDto)
        {
            var token = await _service.Register(userDto);
            if (token == null)
                return Unauthorized("Invalid credentials");

            var user = await _service.GetByEmail(userDto.Email);
            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                token,
                isAdmin = user.IsAdmin
            });
        }

        [HttpPost("/login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var token = await _service.Login(loginDto);
            if (token == null)
                return Unauthorized("Invalid credentials");

            var user = await _service.GetByEmail(loginDto.Email);
            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                token,
                isAdmin = user.IsAdmin
            });
        }



    }
}
