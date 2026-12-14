using System;

namespace AutorizacionSri.Application.Interfaces
{
    public interface IActTokenService
    {
        Task<bool> ActualizarTokenAsync(string ruc, string token);
    }
}
