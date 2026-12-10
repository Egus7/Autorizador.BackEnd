using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography;

namespace AutorizacionSri.Api.Authentication
{
    public class AdminAuthorizeAttribute : Attribute, IAuthorizationFilter
    {       
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();

            string? tokenAdmin = configuration["AdminAuth:Token"];
            string? authorization = context.HttpContext.Request.Headers.Authorization.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(tokenAdmin) || string.IsNullOrWhiteSpace(authorization) || 
                !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new UnauthorizedObjectResult(new 
                {
                    mensaje = "No se proporcionó token de autenticación válido para el administrador."
                });
                return;
            }

            string token = authorization["Bearer ".Length..].Trim();

            if (!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(token), System.Text.Encoding.UTF8.GetBytes(tokenAdmin)))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    mensaje = "Token administrativo inválido."
                });
            }

        }

    }
}
