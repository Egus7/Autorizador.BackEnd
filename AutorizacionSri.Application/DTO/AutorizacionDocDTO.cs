using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Application.DTO
{
    public class AutorizacionDocDTO
    {
        public string ClaveAcceso { get; set; } = string.Empty;
        public AmbienteSri AmbienteSri { get; set; }
    }
}
