using System;
using System.Collections.Generic;
using System.Text;

namespace AutorizacionSri.Application.DTO
{
    public class FirmarXmlRequestDTO
    {
        public string XmlBase64 { get; set; } = string.Empty;
        public string CertificadoFirma { get; set; } = string.Empty;
        public string ClaveFirma { get; set; } = string.Empty;
    }
}
