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
        public IActionResult Post([FromBody] string password)
        {
            return Ok(_passwordService.GetStrength(password));
        }
    }
}
