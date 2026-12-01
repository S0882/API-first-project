using Microsoft.AspNetCore.Mvc;
using Services;
using Zxcvbn;

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordsController : ControllerBase
    {
        private readonly IPasswordService _passwordService;

        public PasswordsController(IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        // POST api/<PasswordsController>
        [HttpPost("Password")]
        //The assignment asks the password check to return the score: the body is the password as a JSON string, and this route is api/Passwords/Password
        public IActionResult Post([FromBody] string password)
        {
            return Ok(_passwordService.GetStrength(password));
        }
    }
}
