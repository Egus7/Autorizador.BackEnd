using System;
using System.Collections.Generic;
using System.Text;

namespace AutorizacionSri.Application.DTO
{
    public class CredencialGeneradaDTO
    {
        public Guid EmpresaId { get; set; }

        public Guid CredencialId { get; set; }

        public string Ruc { get; set; } = string.Empty;

        public string NombreSistema { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
    }
}
