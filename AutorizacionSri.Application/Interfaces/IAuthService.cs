using AutorizacionSri.Domain.Models;

namespace AutorizacionSri.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Credencial?> ValidarTokenAsync(string token);
    }
}
