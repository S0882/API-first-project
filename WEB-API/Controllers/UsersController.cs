using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Entities;
using Services;
using Repository.DB;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {

        private readonly IUserService _userService;
        private readonly IPasswordService _passwordService;

        public UsersController(IUserService userService, IPasswordService passwordService)
        {
           _userService = userService;
            _passwordService = passwordService;
        }

        // GET api/<User>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            User? user = await _userService.GetByIdAsync(id);
            if(user != null)
                return Ok(user);
            
            return NotFound();
        }

        // POST api/<User>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            //האם נכון לעשות את זה בסרביס ולא כאן? או לפחות לעשות בתוספת גם בסרביס?
            int strengh = _passwordService.GetStrength(user.Password);
            if (strengh < 2)
            {
                return BadRequest("The password is too weak.");
            }
            user = await _userService.RegisterAsync(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id },user);
        }

      
        [HttpPost("Login")]
        public async Task<ActionResult<User>> Post([FromBody] UserLogin loginUser)
        {
            User? user = await _userService.LoginAsync(loginUser);
            if(user == null)
                return NoContent();

            return Ok(user);
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] User userToUpdate)
        {
            User? user = await _userService.UpdateAsync(id, userToUpdate);  
            if(user == null)
                return NotFound($"User with id {id} was not found.");

            return Ok();
        }
    }
}
