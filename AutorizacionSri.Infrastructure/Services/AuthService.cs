using AutorizacionSri.Application.Interfaces;
using AutorizacionSri.Domain.Models;
using AutorizacionSri.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutorizacionSri.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AutSriDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(AutSriDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<Credencial?> ValidarTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            string tokenHash = _tokenService.GenerarHash(token);

            return await _context.Credenciales.AsNoTracking().Include(x => x.Empresa)
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash && x.Activa && x.Empresa.Activa);
        }

    }
}
