using AutorizacionSri.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace AutorizacionSri.Infrastructure.Security
{
    public class TokenService : ITokenService
    {
        private readonly PasswordHasher<string> _passwordHasher;

        public TokenService()
        {
            _passwordHasher = new PasswordHasher<string>();
        }

        public string GenerarToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            string token = Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');

            return $"ax1_{token}";
        }

        public string GenerarHash(string token)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(bytes);
        }

        // Generar hash de contraseña de administrador
        public string GenerarHashPasswordAdmin(string password)
        {
            return _passwordHasher.HashPassword("Admin", password);
        }

        public bool ValidarPasswordAdmin(string password, string passwordHash)
        {
            var resultado = _passwordHasher.VerifyHashedPassword("Admin", passwordHash, password);
            return resultado != PasswordVerificationResult.Failed;
        }

    }
}
