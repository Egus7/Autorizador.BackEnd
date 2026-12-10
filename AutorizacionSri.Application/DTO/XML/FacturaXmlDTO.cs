
namespace AutorizacionSri.Application.DTO.XML
{
    public class FacturaXMLDTO : DocumentoXmlDTO
    {
        public decimal TotalSinImpuestos { get; set; }
        public decimal TotalDescuento { get; set; }
        public decimal Propina { get; set; }
        public decimal ImporteTotal { get; set; }
        public List<TotalImpuestoXmlDTO> TotalConImpuestos { get; set; } = new();
        public List<PagoXmlDTO> Pagos { get; set; } = new();
        public List<DetalleFacturaXmlDTO> Detalles { get; set; } = new();

    }

    public class TotalImpuestoXmlDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string CodigoPorcentaje { get; set; } = string.Empty;
        public decimal DescuentoAdicional { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal Valor { get; set; }
    }

    public class PagoXmlDTO
    {
        public string FormaPago { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public int? Plazo { get; set; }
        public string? UnidadTiempo { get; set; }
    }

    public class DetalleFacturaXmlDTO
    {
        public string CodigoPrincipal { get; set; } = string.Empty;
        public string? CodigoAuxiliar { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string? Unidad { get; set; }

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal PrecioTotalSinImpuesto { get; set; }

        // Impuestos aplicados al detalle
        public List<ImpuestoXmlDTO> Impuestos { get; set; } = new();
        // Información adicional propia del detalle
        public List<CampoAdicionalXmlDTO> DetallesAdicionales { get; set; } = new();
    }

    public class ImpuestoXmlDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string CodigoPorcentaje { get; set; } = string.Empty;
        public decimal Tarifa { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal Valor { get; set; }
    }
}
