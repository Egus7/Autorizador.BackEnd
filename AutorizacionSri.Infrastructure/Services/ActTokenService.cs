using AutorizacionSri.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace AutorizacionSri.Infrastructure.Services
{
    public class ActTokenService : IActTokenService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ActTokenService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<bool> ActualizarTokenAsync(string ruc, string token)
        {
            var url = _configuration["Integraciones:AxisFact:UrlActualizarToken"];
            var apiKey = _configuration["Integraciones:AxisFact:ApiKey"];

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("La configuración de integración está incompleta.");

            var urlCompleta = $"{url}?ruc={Uri.EscapeDataString(ruc)}&token={Uri.EscapeDataString(token)}";

            using var request = new HttpRequestMessage(HttpMethod.Post, urlCompleta);
            request.Headers.Add("X-Integration-Key", apiKey);
            using var response = await _httpClient.SendAsync(request);

            return response.IsSuccessStatusCode;
        }

    }
}
