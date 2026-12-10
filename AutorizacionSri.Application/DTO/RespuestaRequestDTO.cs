
namespace AutorizacionSri.Application.DTO
{
    public class RespuestaRequestDTO
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string? Respuesta { get; set; }
    }
}
