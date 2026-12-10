using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Application.DTO
{
    public class RecepcionDocDTO
    {
        public string XmlFirmado { get; set; } = string.Empty;
        public AmbienteSri AmbienteSri { get; set; }
    }
}
