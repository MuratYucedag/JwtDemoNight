using JwtDemoNight.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JwtDemoNight.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenGenerator _jwtGenerator;

        public AuthController()
        {
            // Normalde dependency injection ile alınır, şimdilik direkt oluşturuyoruz
            _jwtGenerator = new JwtTokenGenerator();
        }

        [HttpPost("createToken")]
        public IActionResult CreateToken([FromBody] UserInfo user)
        {
            if (user == null)
            {
                return BadRequest("Kullanıcı bilgisi boş olamaz.");
            }

            var token = _jwtGenerator.GenerateToken(user);

            return Ok(new { Token = token });
        }
    }
}