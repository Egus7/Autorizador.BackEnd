using System.Xml.Serialization;

namespace AutorizacionSri.Domain.Models.XMLModels
{
    [XmlRoot("notaDebito")]
    public class NotaDebitoXML
    {
        [XmlAttribute("id")]
        public string Id { get; set; } = "comprobante";

        [XmlAttribute("version")]
        public string Version { get; set; } = "1.0.0";
        
        [XmlElement("infoTributaria")]
        public InfoTributaria InfoTributaria { get; set; } = new();

        [XmlElement("infoNotaDebito")]
        public InfoNotaDebito InfoNotaDebito { get; set; } = new();

        [XmlArray("motivos")]
        [XmlArrayItem("motivo")]
        public List<Motivo> Motivos { get; set; } = new();

        [XmlElement("infoAdicional")]
        public InfoAdicional? InfoAdicional { get; set; }
    }

    #region InfoNotaDebito
    public class InfoNotaDebito
    {
        [XmlElement("fechaEmision")]
        public string FechaEmision { get; set; } = string.Empty;

        [XmlElement("dirEstablecimiento")]
        public string DirEstablecimiento { get; set; } = string.Empty;

        [XmlElement("tipoIdentificacionComprador")]
        public string TipoIdentificacionComprador { get; set; } = string.Empty;

        [XmlElement("razonSocialComprador")]
        public string RazonSocialComprador { get; set; } = string.Empty;

        [XmlElement("identificacionComprador")]
        public string IdentificacionComprador { get; set; } = string.Empty;

        [XmlElement("contribuyenteEspecial")]
        public string? ContribuyenteEspecial { get; set; }
        public bool ShouldSerializeContribuyenteEspecial() => !string.IsNullOrWhiteSpace(ContribuyenteEspecial);

        [XmlElement("obligadoContabilidad")]
        public string ObligadoContabilidad { get; set; } = string.Empty;

        [XmlElement("codDocModificado")]
        public string CodDocModificado { get; set; } = string.Empty;

        [XmlElement("numDocModificado")]
        public string NumDocModificado { get; set; } = string.Empty;

        [XmlElement("fechaEmisionDocSustento")]
        public string FechaEmisionDocSustento { get; set; } = string.Empty;

        [XmlElement("totalSinImpuestos")]
        public string TotalSinImpuestos { get; set; } = string.Empty;

        [XmlElement("impuestos")]
        public Impuestos Impuestos { get; set; } = new Impuestos();

        [XmlElement("valorTotal")]
        public string ValorTotal { get; set; } = string.Empty;

        //[XmlElement("pagos")]
        //public Pagos Pagos { get; set; } = new Pagos();
    }
    #endregion

    #region Motivos

    public class Motivos
    {
        [XmlElement("motivo")]
        public List<Motivo> Motivo { get; set; } = new List<Motivo>();
    }

    public class Motivo
    {
        [XmlElement("razon")]
        public string Razon { get; set; } = string.Empty;

        [XmlElement("valor")]
        public string Valor { get; set; } = string.Empty;
    }
    #endregion

}
