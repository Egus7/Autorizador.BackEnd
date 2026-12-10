using AutorizacionSri.Application.DTO.XML;
using AutorizacionSri.Application.Interfaces.IXml;
using System.Text;

namespace AutorizacionSri.Infrastructure.Services.XMLService
{
    public class GenerarXmlService : IXmlService
    {
        private readonly FacturaXMLService _facturaXmlService;
        private readonly GuiaRemisionXMLService _guiaRemisionXmlService;
        public GenerarXmlService(FacturaXMLService facturaXmlService, GuiaRemisionXMLService guiaRemisionXmlService)
        {
            _facturaXmlService = facturaXmlService;
            _guiaRemisionXmlService = guiaRemisionXmlService;
        }

        public Task<string> GenerarXmlAsync(string tipoDocumento, DocumentoXmlDTO documento)
        {
            return tipoDocumento.Trim().ToUpperInvariant() switch
            {
                "01" when documento is FacturaXMLDTO factura => _facturaXmlService.GenerarFacturaXmlAsync(factura),
                "06" when documento is GuiaRemisionXmlDTO guiaRemision => _guiaRemisionXmlService.GenerarGuiaRemisionXmlAsync(guiaRemision),

                _ => throw new NotSupportedException($"Tipo de documento no válido: {tipoDocumento}")
            };
        }

        public class Utf8StringWriter : StringWriter
        {
            public Utf8StringWriter(IFormatProvider formatProvider) : base(formatProvider)
            {
            }
            public override Encoding Encoding => Encoding.UTF8;
        }

    }
}
