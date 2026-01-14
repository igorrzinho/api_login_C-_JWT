using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiAutenticacaoDotNet8.Services;
using Microsoft.AspNetCore.Authorization;
using ApiAutenticacaoDotNet8.DTO;

namespace ApiAutenticacaoDotNet8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> GenerateToken([FromBody] LoginDto login)
        {
            var result = await _userService.GenerateToken(login.Email, login.Password);
            if (result == null)
                return Unauthorized();
            return Ok(result);
        }

        [HttpPost]
        [Route("Create")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
        {
            if (userDto == null)
                return BadRequest("User data is null");

            var newUser = await _userService.CreateUser(userDto);
            if (newUser == null)
                return StatusCode(500, "A problem happened while handling your request.");
            
            return Ok(newUser);
        }

        [HttpPost]
        [Authorize]
        [Route("authenticationnecessary")]
        public ActionResult Authentication()
        {
            return Ok("Autenticado");
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("authenticationnotnecessary")]
        public ActionResult NotAuthentication()
        {
            return Ok("Rota não autenticada");
        }
    }
}
