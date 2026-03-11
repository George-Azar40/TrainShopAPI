using Microsoft.AspNetCore.Mvc;
using Shop.BLL.Service;
using Shop.DAL.DTO.Request;

namespace Shop.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        public AccountController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = await _authenticationService.RegisterAsync(request);
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user =await _authenticationService.LoginAsync(request);
            if(user.Success)
                return Ok(user);
            return BadRequest(user);
        }

        [HttpGet("confirm")]
        public async Task<IActionResult> Confirm(string token)
        {
            return Ok(new
            {
            message = "confirmed"
            });
            
        }

        [HttpGet("confirmlogin")]
        public async Task<IActionResult> confirmlogin(string token , string email)
        {
            return Ok(new
            {
                message = "Welcome"
            });
        }

    }
}
