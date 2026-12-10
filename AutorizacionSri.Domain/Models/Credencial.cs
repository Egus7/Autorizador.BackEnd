using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AutorizacionSri.Domain.Models
{
    public class Credencial
    {
        [Key]
        public Guid Id { get; set; }
        public Guid EmpresaId { get; set; }
        [ForeignKey(nameof(EmpresaId))]
        [JsonIgnore]
        public Empresa Empresa { get; set; } = null!;
        public string NombreSistema { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
        public bool PermitePruebas { get; set; }
        public bool PermiteProduccion { get; set; }

    }
}
