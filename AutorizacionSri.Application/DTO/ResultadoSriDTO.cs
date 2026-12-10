
namespace AutorizacionSri.Application.DTO
{
    public class ResultadoSriDTO
    {
        public bool Exito { get; set; }
        public string EstadoRecepcion { get; set; } = string.Empty;
        public string EstadoAutorizacion { get; set; } = string.Empty;
        public string? NumeroAutorizacion { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public string? XmlAutorizado { get; set; }
        public List<string> Mensajes { get; set; } = new();
    }

}
