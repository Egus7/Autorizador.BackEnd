using AutorizacionSri.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace AutorizacionSri.Api.Authentication
{
    public class IntAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IAuthService _authService;

        public IntAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
            UrlEncoder encoder, IAuthService authService) : base(options, logger, encoder)
        {
            _authService = authService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Obtener encabezado Authorization
            string? authorization = Request.Headers.Authorization.FirstOrDefault();

            // No se proporcionó token devolver error que no se proporcionó token
            if (string.IsNullOrWhiteSpace(authorization))
                return AuthenticateResult.Fail("No se proporcionó token de autenticación.");

            // Verificar esquema Bearer
            if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.Fail("Esquema de autenticación no válido.");
            }

            // Extraer token
            string token = authorization["Bearer ".Length..].Trim();

            if (string.IsNullOrWhiteSpace(token))
                return AuthenticateResult.Fail("Token de autenticación vacío.");

            // Validar token contra SQL Server
            var credencial = await _authService.ValidarTokenAsync(token);
            if (credencial == null)
                return AuthenticateResult.Fail("Token inválido, revocado o empresa inactiva.");

            // Crear claims de la integración
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, credencial.Id.ToString()),
                new Claim(ClaimTypes.Name, credencial.NombreSistema),
                new Claim("empresa_id", credencial.EmpresaId.ToString()),
                new Claim("ruc", credencial.Empresa.Ruc),
                new Claim("nombre_sistema", credencial.NombreSistema),
                new Claim("permite_pruebas", credencial.PermitePruebas.ToString()),
                new Claim("permite_produccion", credencial.PermiteProduccion.ToString())
            };

            // Crear identidad autenticada
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }

    }
}
