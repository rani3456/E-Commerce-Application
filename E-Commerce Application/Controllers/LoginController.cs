using E_Commerce.Models.Model;
using E_Commerce_Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly JwtTokenService _tokenService;

        public LoginController(JwtTokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Authenticate(LoginModel model)
        {
            if (model.Username == "admin" &&
                model.Password == "1234")
            {
                var token = _tokenService.GenerateToken(model.Username);

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized();
        }

        [Authorize]
        [HttpGet("Get Data")]
        public IActionResult GetData()
        {
            return Ok("Authorized User");
        }
    }
}
