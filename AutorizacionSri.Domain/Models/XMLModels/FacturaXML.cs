using System.Xml.Serialization;

namespace AutorizacionSri.Domain.Models.XMLModels
{
    [XmlRoot("factura")]
    public class FacturaXML
    {
        [XmlAttribute("id")]
        public string Id { get; set; } = "comprobante";

        [XmlAttribute("version")]
        public string Version { get; set; } = "1.1.0";

        [XmlElement("infoTributaria")]
        public InfoTributaria InfoTributaria { get; set; } = new();

        [XmlElement("infoFactura")]
        public InfoFactura InfoFactura { get; set; } = new();

        [XmlArray("detalles")]
        [XmlArrayItem("detalle")]
        public List<Detalle> Detalles { get; set; } = new();

        [XmlElement("infoAdicional")]
        public InfoAdicional? InfoAdicional { get; set; }
    }

    #region InfoTributaria
    public class InfoTributaria
    {
        [XmlElement("ambiente")]
        public int Ambiente { get; set; } = 1;

        [XmlElement("tipoEmision")]
        public int TipoEmision { get; set; } = 1;

        [XmlElement("razonSocial")]
        public string RazonSocial { get; set; } = string.Empty;

        [XmlElement("nombreComercial")]
        public string? NombreComercial { get; set; }
        public bool ShouldSerializeNombreComercial() => !string.IsNullOrWhiteSpace(NombreComercial);

        [XmlElement("ruc")]
        public string Ruc { get; set; } = string.Empty;

        [XmlElement("claveAcceso")]
        public string ClaveAcceso { get; set; } = string.Empty;

        [XmlElement("codDoc")]
        public string CodDoc { get; set; } = string.Empty;

        [XmlElement("estab")]
        public string Estab { get; set; } = string.Empty;

        [XmlElement("ptoEmi")]
        public string PtoEmi { get; set; } = string.Empty;

        [XmlElement("secuencial")]
        public string Secuencial { get; set; } = string.Empty;

        [XmlElement("dirMatriz")]
        public string DirMatriz { get; set; } = string.Empty;

        [XmlElement("regimenMicroempresas")]
        public string? RegimenMicroempresas { get; set; }
        public bool ShouldSerializeRegimenMicroempresas() => !string.IsNullOrWhiteSpace(RegimenMicroempresas);

        [XmlElement("agenteRetencion")]
        public string? AgenteRetencion { get; set; }
        public bool ShouldSerializeAgenteRetencion() => !string.IsNullOrWhiteSpace(AgenteRetencion);

        [XmlElement("contribuyenteRimpe")]
        public string? ContribuyenteRimpe { get; set; }
        public bool ShouldSerializeContribuyenteRimpe() => !string.IsNullOrWhiteSpace(ContribuyenteRimpe);
    }
    #endregion

    #region InfoFactura
    public class InfoFactura
    {
        [XmlElement("fechaEmision")]
        public string FechaEmision { get; set; } = string.Empty;

        [XmlElement("dirEstablecimiento")]
        public string DirEstablecimiento { get; set; } = string.Empty;

        [XmlElement("contribuyenteEspecial")]
        public string? ContribuyenteEspecial { get; set; }
        public bool ShouldSerializeContribuyenteEspecial() => !string.IsNullOrWhiteSpace(ContribuyenteEspecial);

        [XmlElement("obligadoContabilidad")]
        public string ObligadoContabilidad { get; set; } = string.Empty;

        [XmlElement("tipoIdentificacionComprador")]
        public string TipoIdentificacionComprador { get; set; } = string.Empty;

        [XmlElement("guiaRemision")]
        public string? GuiaRemision { get; set; }
        public bool ShouldSerializeGuiaRemision() => !string.IsNullOrWhiteSpace(GuiaRemision);

        [XmlElement("razonSocialComprador")]
        public string RazonSocialComprador { get; set; } = string.Empty;

        [XmlElement("identificacionComprador")]
        public string IdentificacionComprador { get; set; } = string.Empty;

        [XmlElement("direccionComprador")]
        public string DireccionComprador { get; set; } = string.Empty;

        [XmlElement("totalSinImpuestos")]
        public string TotalSinImpuestos { get; set; } = string.Empty;

        [XmlElement("totalDescuento")]
        public string TotalDescuento { get; set; } = string.Empty;

        [XmlElement("totalConImpuestos")]
        public TotalConImpuestos TotalConImpuestos { get; set; } = new();

        [XmlElement("propina")]
        public string Propina { get; set; } = string.Empty;

        [XmlElement("importeTotal")]
        public string ImporteTotal { get; set; } = string.Empty;

        [XmlElement("moneda")]
        public string Moneda { get; set; } = string.Empty;

        [XmlElement("pagos")]
        public Pagos Pagos { get; set; } = new Pagos();
    }

    public class TotalImpuesto
    {
        [XmlElement("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [XmlElement("codigoPorcentaje")]
        public string CodigoPorcentaje { get; set; } = string.Empty;

        [XmlElement("descuentoAdicional")]
        public string DescuentoAdicional { get; set; } = string.Empty;

        [XmlElement("baseImponible")]
        public string BaseImponible { get; set; } = string.Empty;

        [XmlElement("valor")]
        public string Valor { get; set; } = string.Empty;
    }
    public class TotalConImpuestos
    {
        [XmlElement("totalImpuesto")]
        public List<TotalImpuesto> TotalImpuesto { get; set; } = new();
    }
    public class Pago
    {
        [XmlElement("formaPago")]
        public string FormaPago { get; set; } = string.Empty;

        [XmlElement("total")]
        public string Total { get; set; } = string.Empty;

        [XmlElement("plazo")]
        public string Plazo { get; set; } = string.Empty;

        [XmlElement("unidadTiempo")]
        public string UnidadTiempo { get; set; } = string.Empty;
    }
    public class Pagos
    {
        [XmlElement("pago")]
        public List<Pago> Pago { get; set; } = new List<Pago>();
    }
    #endregion

    #region Detallles
    public class DetAdicional
    {
        [XmlElement("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [XmlElement("valor")]
        public string Valor { get; set; } = string.Empty;
    }
    public class DetallesAdicionales
    {
        [XmlElement("detAdicional")]
        public List<DetAdicional>? DetAdicional { get; set; }
        public bool ShouldSerializeDetAdicional() => DetAdicional?.Any() == true;

    }
    public class Impuesto
    {
        [XmlElement("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [XmlElement("codigoPorcentaje")]
        public string CodigoPorcentaje { get; set; } = string.Empty;

        [XmlElement("tarifa")]
        public string Tarifa { get; set; } = string.Empty;

        [XmlElement("baseImponible")]
        public string BaseImponible { get; set; } = string.Empty;

        [XmlElement("valor")]
        public string Valor { get; set; } = string.Empty;
    }
    public class Impuestos
    {
        [XmlElement("impuesto")]
        public List<Impuesto> Impuesto { get; set; } = new List<Impuesto>();
    }
    public class Detalle
    {
        [XmlElement("codigoPrincipal")]
        public string CodigoPrincipal { get; set; } = string.Empty;

        [XmlElement("codigoAuxiliar")]
        public string? CodigoAuxiliar { get; set; }
        public bool ShouldSerializeCodigoAuxiliar() => !string.IsNullOrWhiteSpace(CodigoAuxiliar);

        [XmlElement("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [XmlElement("unidad")]
        public string? Unidad { get; set; }
        public bool ShouldSerializeUnidad() => !string.IsNullOrWhiteSpace(Unidad);

        [XmlElement("cantidad")]
        public string Cantidad { get; set; } = string.Empty;

        [XmlElement("precioUnitario")]
        public string PrecioUnitario { get; set; } = string.Empty;

        [XmlElement("descuento")]
        public string Descuento { get; set; } = string.Empty;

        [XmlElement("precioTotalSinImpuesto")]
        public string PrecioTotalSinImpuesto { get; set; } = string.Empty;

        [XmlElement("detallesAdicionales")]
        public DetallesAdicionales? DetallesAdicionales { get; set; }
        public bool ShouldSerializeDetallesAdicionales() => DetallesAdicionales?.DetAdicional?.Any() == true;

        [XmlElement("impuestos")]
        public Impuestos Impuestos { get; set; } = new Impuestos();
    }

    public class Detalles
    {
        [XmlElement("detalle")]
        public List<Detalle> Detalle { get; set; } = new List<Detalle>();
    }
    #endregion

    #region Campo adicional
    public class CampoAdicional
    {
        [XmlAttribute("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [XmlText]
        public string Valor { get; set; } = string.Empty;
    }
    public class InfoAdicional
    {
        [XmlElement("campoAdicional")]
        public List<CampoAdicional> CampoAdicional { get; set; } = new List<CampoAdicional>();
    }
    #endregion

}
