using AutorizacionSri.Application.DTO;
using AutorizacionSri.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutorizacionSri.Api.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/admin/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public AuthController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO dto)
        {
            string usuario = _configuration["AdminAuth:Usuario"] ?? string.Empty;
            string passwordHash = _configuration["AdminAuth:PasswordHash"] ?? string.Empty;
            string tokenAdmin = _configuration["AdminAuth:Token"] ?? string.Empty;


            if (string.IsNullOrWhiteSpace(tokenAdmin) || dto.Usuario != usuario || !_tokenService.ValidarPasswordAdmin(dto.Password, passwordHash))
            {
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
            }

            return Ok(new { token = tokenAdmin });
        }

    }
}
