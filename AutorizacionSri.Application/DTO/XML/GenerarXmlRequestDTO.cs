using System.Text.Json;

namespace AutorizacionSri.Application.DTO.XML
{
    public class GenerarXmlRequestDTO
    {
        public string TipoDocumento { get; set; } = string.Empty;
        public JsonElement Documento { get; set; }
    }
}
