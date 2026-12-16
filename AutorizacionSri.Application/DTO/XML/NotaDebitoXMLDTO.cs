using System;

namespace AutorizacionSri.Application.DTO.XML
{
    public class NotaDebitoXMLDTO : DocumentoXmlDTO
    {
        public string CodDocModificado { get; set; } = string.Empty;
        public string NumDocModificado { get; set; } = string.Empty;
        public DateTime FechaEmisionDocSustento { get; set; }
        public decimal TotalSinImpuestos { get; set; }
        public List<ImpuestoXmlDTO> Impuestos { get; set; } = new();
        public decimal ValorTotal { get; set; }
        //public List<PagoXmlDTO> Pagos { get; set; } = new();
        public List<MotivosXmlDTO> Motivos { get; set; } = new();
    }

    public class MotivosXmlDTO
    {
        public string Razon { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }

}
