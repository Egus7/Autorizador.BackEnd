using System.Xml.Serialization;

namespace AutorizacionSri.Domain.Models.XMLModels
{
    [XmlRoot("guiaRemision")]
    public class GuiaRemisionXML
    {
        [XmlAttribute("id")]
        public string Id { get; set; } = "comprobante";

        [XmlAttribute("version")]
        public string Version { get; set; } = "1.1.0";

        [XmlElement("infoTributaria")]
        public InfoTributaria InfoTributaria { get; set; } = new();

        [XmlElement("infoGuiaRemision")]
        public InfoGuiaRemision InfoGuiaRemision { get; set; } = new();

        [XmlArray("destinatarios")]
        [XmlArrayItem("destinatario")]
        public List<Destinatario> Destinatarios { get; set; } = new();

        [XmlElement("infoAdicional")]
        public InfoAdicional? InfoAdicional { get; set; }
    }

    public class InfoGuiaRemision
    {
        [XmlElement("dirEstablecimiento")]
        public string DirEstablecimiento { get; set; } = string.Empty;

        [XmlElement("dirPartida")]
        public string DirPartida { get; set; } = string.Empty;

        [XmlElement("razonSocialTransportista")]
        public string RazonSocialTransportista { get; set; } = string.Empty;

        [XmlElement("tipoIdentificacionTransportista")]
        public string? TipoIdentificacionTransportista { get; set; }

        [XmlElement("rucTransportista")]
        public string RucTransportista { get; set; } = string.Empty;

        [XmlElement("obligadoContabilidad")]
        public string ObligadoContabilidad { get; set; } = string.Empty;

        [XmlElement("fechaIniTransporte")]
        public string FechaIniTransporte { get; set; } = string.Empty;

        [XmlElement("fechaFinTransporte")]
        public string FechaFinTransporte { get; set; } = string.Empty;

        [XmlElement("placa")]
        public string Placa { get; set; } = string.Empty;
    }

    public class Destinatario
    {
        [XmlElement("identificacionDestinatario")]
        public string IdentificacionDestinatario { get; set; } = string.Empty;

        [XmlElement("razonSocialDestinatario")]
        public string RazonSocialDestinatario { get; set; } = string.Empty;

        [XmlElement("dirDestinatario")]
        public string DirDestinatario { get; set; } = string.Empty;

        [XmlElement("motivoTraslado")]
        public string MotivoTraslado { get; set; } = string.Empty;

        [XmlElement("codEstabDestino")]
        public string CodEstabDestino { get; set; } = string.Empty;

        [XmlElement("ruta")]
        public string Ruta { get; set; } = string.Empty;

        [XmlElement("codDocSustento")]
        public string? CodDocSustento { get; set; } = string.Empty;
        public bool ShouldSerializeCodDocSustento() => !string.IsNullOrWhiteSpace(CodDocSustento);

        [XmlElement("numDocSustento")]
        public string? NumDocSustento { get; set; } = string.Empty;
        public bool ShouldSerializeNumDocSustento() => !string.IsNullOrWhiteSpace(NumDocSustento);

        [XmlElement("numAutDocSustento")]
        public string? NumAutDocSustento { get; set; } = string.Empty;
        public bool ShouldSerializeNumAutDocSustento() => !string.IsNullOrWhiteSpace(NumAutDocSustento);

        [XmlElement("fechaEmisionDocSustento")]
        public string? FechaEmisionDocSustento { get; set; } = string.Empty;
        public bool ShouldSerializeFechaEmisionDocSustento() => !string.IsNullOrWhiteSpace(FechaEmisionDocSustento);

        [XmlArray("detalles")]
        [XmlArrayItem("detalle")]
        public List<DetalleGR> Detalles { get; set; } = new();
    }

    public class DetalleGR
    {
        [XmlElement("codigoInterno")]
        public string CodigoInterno { get; set; } = string.Empty;

        [XmlElement("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [XmlElement("cantidad")]
        public string Cantidad { get; set; } = string.Empty;
    }
}
