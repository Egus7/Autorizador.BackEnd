using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Application.DTO.XML
{
    public class DocumentoXmlDTO
    {
        public AmbienteSri Ambiente { get; set; }

        public DateTime FechaEmision { get; set; }

        public string Secuencial { get; set; } = string.Empty;

        public string ClaveAcceso { get; set; } = string.Empty;

        public EmisorXmlDTO Emisor { get; set; } = null!;

        public EstablecimientoXmlDTO Establecimiento { get; set; } = null!;

        public ClienteXmlDTO Cliente { get; set; } = null!;

        public List<CampoAdicionalXmlDTO> InformacionAdicional { get; set; } = new();
    }

    public class EmisorXmlDTO
    {
        public string Ruc { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string NombreComercial { get; set; } = string.Empty;
        public string DireccionMatriz { get; set; } = string.Empty;
        public bool ObligadoContabilidad { get; set; }
        public string? ContribuyenteRimpe { get; set; }
    }
    public class EstablecimientoXmlDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string PuntoEmision { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }

    public class ClienteXmlDTO
    {
        public string TipoIdentificacion { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
    }
    public class CampoAdicionalXmlDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
    }

}
