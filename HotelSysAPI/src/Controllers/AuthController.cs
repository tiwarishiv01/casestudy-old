using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public AuthController(IUserRepository userRepository, JwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] AuthRequestDto dto)
        {
            var user = _userRepository.GetByUserName(dto.UserName);
            if (user == null || !PasswordHasher.VerifyPassword(dto.Password, user.UserPassword))
                return Unauthorized(new { message = "Invalid credentials." });

            var claims = new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.UserName),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
            };

            var token = _jwtTokenGenerator.GenerateToken(claims);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Role = user.Role,
                UserName = user.UserName
            });
        }
    }
}