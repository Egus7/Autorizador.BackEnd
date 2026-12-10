using System;

namespace AutorizacionSri.Application.DTO.XML
{
    public class GuiaRemisionXmlDTO : DocumentoXmlDTO
    {

        public string DireccionEstablecimiento { get; set; } = string.Empty;
        public string PuntoPartida { get; set; } = string.Empty;
        public string RazonSocialTransportista { get; set; } = string.Empty;
        public string TipoIdentificacionTransportista { get; set; } = string.Empty;
        public string RucTransportista { get; set; } = string.Empty;
        public bool ObligadoContabilidad { get; set; }
        public DateTime FechaInicioTransporte { get; set; }
        public DateTime FechaFinTransporte { get; set; }
        public string Placa { get; set; } = string.Empty;
        public List<DestinatarioGuiaXmlDTO> Destinatarios { get; set; } = new();
    }
    
    public class DestinatarioGuiaXmlDTO
    {
        public string IdentificacionDestinatario { get; set; } = string.Empty;
        public string RazonSocialDestinatario { get; set; } = string.Empty;
        public string DireccionDestinatario { get; set; } = string.Empty;
        public string MotivoTraslado { get; set; } = string.Empty;
        public string CodigoEstablecimientoDestino { get; set; } = string.Empty;
        public string? Ruta { get; set; }
        public string? CodigoDocumentoSustento { get; set; }
        public string? NumeroDocumentoSustento { get; set; }
        public string? NumeroAutorizacionDocumentoSustento { get; set; }
        public DateTime? FechaEmisionDocumentoSustento { get; set; }

        public List<DetalleGuiaRemisionXmlDTO> Detalles { get; set; } = new();
    }

    public class DetalleGuiaRemisionXmlDTO
    {
        public string CodigoInterno { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
    }
}
