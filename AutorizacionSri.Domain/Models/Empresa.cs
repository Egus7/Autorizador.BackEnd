using System.ComponentModel.DataAnnotations;

namespace AutorizacionSri.Domain.Models
{
    public class Empresa
    {
        [Key]
        public Guid Id { get; set; }
        public string Ruc { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;

        public List<Credencial> Credenciales { get; set; } = new List<Credencial>();
    }
}
