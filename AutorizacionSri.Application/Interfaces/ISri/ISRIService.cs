using AutorizacionSri.Application.DTO;
using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Application.Interfaces.ISri
{
    public interface ISRIService
    {
        Task<string> EnviarDocumento(byte[] xmlFirmado, AmbienteSri ambiente);
        Task<string> AutorizarDocumento(string claveAcceso, AmbienteSri ambiente);
        ResultadoSriDTO ProcesarRespuestaRecepcion(string xml);
        ResultadoSriDTO ProcesarRespuestaAutorizacion(string xml);
    }
}
