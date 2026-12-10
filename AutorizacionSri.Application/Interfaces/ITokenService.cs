
namespace AutorizacionSri.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerarToken();
        string GenerarHash(string token);
        string GenerarHashPasswordAdmin(string password);
        bool ValidarPasswordAdmin(string password, string passwordHash);
    }
}
