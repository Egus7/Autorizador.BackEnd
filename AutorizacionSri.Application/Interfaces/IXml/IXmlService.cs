using AutorizacionSri.Application.DTO.XML;

namespace AutorizacionSri.Application.Interfaces.IXml
{
    public interface IXmlService
    {
        Task<string> GenerarXmlAsync(string tipoDocumento, DocumentoXmlDTO documento);
    }
}
