using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Entities;
using Services;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {

        private readonly IUserService _userService;
        private readonly IPasswordService _passwordService;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, IPasswordService passwordService, IMapper mapper)
        {
           _userService = userService;
            _passwordService = passwordService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DtoUserPresentation>> Get(int id)
        {
            User? user = await _userService.GetByIdAsync(id);
            if(user == null)
                return NotFound();

            DtoUserPresentation dtoUser = _mapper.Map<DtoUserPresentation>(user);
            return Ok(dtoUser);
        }

        //The assignment asks controller actions to use DTOs (for example UserDto), not the entity User
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            int strengh = _passwordService.GetStrength(user.Password);
            if (strengh < 2)
            {
                return BadRequest("The password is too weak.");
            }

            user = await _userService.RegisterAsync(user);
            DtoUserPresentation dtoUser = _mapper.Map<DtoUserPresentation>(user);
            return CreatedAtAction(nameof(Get), new { id = dtoUser.Id }, dtoUser);
        }

      
        [HttpPost("Login")]
        public async Task<ActionResult<DtoUserPresentation>> Post([FromBody] DtoUserLogin dtoUserLogin)
        {
            User userLogin = _mapper.Map<User>(dtoUserLogin);
            User? user = await _userService.LoginAsync(userLogin);
            if(user == null)
                return NoContent();

            DtoUserPresentation dtoUser = _mapper.Map<DtoUserPresentation>(user);
            return Ok(dtoUser);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] DtoUserForUpdate dtoUserForUpdate)
        {
            User userFotUpdate = _mapper.Map<User>(dtoUserForUpdate);
            
            int strengh = _passwordService.GetStrength(userFotUpdate.Password);
            if (strengh < 2)
            {
                return BadRequest("The password is too weak.");
            }

            User? user = await _userService.UpdateAsync(id, userFotUpdate);
            if (user == null)
                return NotFound($"User with id {id} was not found.");

            return Ok();
        }
    }
}
