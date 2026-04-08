using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")] //api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _usersService;
        public AuthController(IUserService userService)
        {
            _usersService = userService;
        }
        //Register()
        //{

        //}
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequests registerRequest)
        {
            //AuthenticationResponse? response = await _usersService.Register(registerRequest);
            if (registerRequest == null)
            {
                return BadRequest("Invalid registration");
            }

            //Call the UsersService to handle registration
            AuthenticationResponse? response = await _usersService.Register(registerRequest);
            if (response == null || response.Success == false)
            {
                return BadRequest(response);
            }
            return Ok(response);

        }

        //Login()
        //{

        //}
        [HttpPost("login")]
        public async Task<IActionResult?> Login(LogginRequest logginRequest)
        {
            if (logginRequest == null)
            {
                return BadRequest("Invalid login request");
            }
            //Call the UsersService to handle login
            AuthenticationResponse? response = await _usersService.Login(logginRequest);
            if (response == null || response.Success == false)
            {
                return Unauthorized(response);
            }
            return Ok(response);
        }
    }
}
