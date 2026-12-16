using AutorizacionSri.Application.DTO;
using AutorizacionSri.Application.DTO.XML;
using AutorizacionSri.Application.Interfaces;
using AutorizacionSri.Application.Interfaces.ISri;
using AutorizacionSri.Application.Interfaces.IXml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SriController : ControllerBase
    {
        private readonly IFirmaService _firmaService;
        private readonly IXmlService _xmlService;
        private readonly ISRIService _sriService;
        private readonly IRsaService _rsaService;

        public SriController(IFirmaService firmaService, IXmlService xmlService, ISRIService sriService, IRsaService rsaService)
        {
            _firmaService = firmaService;
            _xmlService = xmlService;
            _sriService = sriService;
            _rsaService = rsaService;
        }

        [HttpPost("generar-xml")]
        public async Task<ActionResult<RespuestaRequestDTO>> GenerarXml([FromBody] GenerarXmlRequestDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TipoDocumento))
                {
                    return BadRequest(new RespuestaRequestDTO
                    {
                        Exito = false, Mensaje = "El tipo de documento es obligatorio."
                    });
                }

                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                string tipoDocumento = request.TipoDocumento.Trim().ToUpperInvariant();
                DocumentoXmlDTO documento = tipoDocumento switch
                {
                    "01" => request.Documento.Deserialize<FacturaXMLDTO>(opciones)
                        ?? throw new ArgumentException("Los datos de la factura no son válidos."),

                    "05" => request.Documento.Deserialize<NotaDebitoXMLDTO>(opciones)
                    ?? throw new ArgumentException("Los datos de la nota de débito no son válidos."),

                    "06" => request.Documento.Deserialize<GuiaRemisionXmlDTO>(opciones)
                        ?? throw new ArgumentException("Los datos de la guía de remisión no son válidos."),

                    _ => throw new NotSupportedException($"Tipo de documento no válido: {tipoDocumento}")
                };

                // Validar permiso del ambiente
                if (!TienePermisoAmbiente(documento.Ambiente))
                    return AmbienteNoAutorizado();

                string xml = await _xmlService.GenerarXmlAsync(request.TipoDocumento, documento);
                string xmlBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(xml));

                return Ok(new RespuestaRequestDTO
                {
                    Exito = true, Mensaje = "XML generado correctamente.", Respuesta = xmlBase64
                });

            }
            catch (JsonException)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = "La estructura JSON del documento no es válida."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = ex.Message
                });
            }
        }

        [HttpPost("firmar-xml")]
        public ActionResult<RespuestaRequestDTO> FirmarXml(FirmarXmlRequestDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.XmlBase64))
                    throw new ArgumentException("El XML es obligatorio.");

                if (string.IsNullOrWhiteSpace(request.CertificadoFirma))
                    throw new ArgumentException("La firma electrónica es obligatorio.");

                if (string.IsNullOrWhiteSpace(request.ClaveFirma))
                    throw new ArgumentException("La clave de la firma es obligatoria.");

                byte[] xmlBytes = Convert.FromBase64String(request.XmlBase64);
                byte[] certificadoBytes = Convert.FromBase64String(request.CertificadoFirma);
                string claveFirma = request.ClaveFirma;
                // Desencriptar la clave firma
                claveFirma = _rsaService.Desencriptar(claveFirma);

                string xml = System.Text.Encoding.UTF8.GetString(xmlBytes);
                // Validar fecha de expiración del certificado
                DateTime fechaExpiracion = _firmaService.ObtenerFechaExpiracion(certificadoBytes, claveFirma);
                if (fechaExpiracion <= DateTime.Now)
                {
                    return Ok(new RespuestaRequestDTO
                    {
                        Exito = false, Mensaje = $"La firma electrónica está caducada."
                    });
                }

                byte[] xmlFirmado = _firmaService.FirmarXml(xml, certificadoBytes, claveFirma);
                string xmlFirmadoBase64 = Convert.ToBase64String(xmlFirmado);

                return Ok(new RespuestaRequestDTO
                {
                    Exito = true, Mensaje = "XML firmado correctamente.", Respuesta = xmlFirmadoBase64
                });
            }
            catch (FormatException)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = "El XML o el certificado no tienen un formato válido."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new RespuestaRequestDTO { Exito = false, Mensaje = ex.Message });
            }
        }

        [HttpPost("recepcion")]
        public async Task<ActionResult<RespuestaRequestDTO>> Recepcion([FromBody] RecepcionDocDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.XmlFirmado))
                    throw new ArgumentException("El XML firmado es obligatorio.");

                if (!Enum.IsDefined(typeof(AmbienteSri), request.AmbienteSri))
                    throw new ArgumentException("El ambiente SRI no es válido.");

                byte[] xmlFirmadoByte = Convert.FromBase64String(request.XmlFirmado);
                string xml = System.Text.Encoding.UTF8.GetString(xmlFirmadoByte);

                AmbienteSri ambienteXml = ObtenerAmbienteXml(xml);
                if (ambienteXml != request.AmbienteSri)
                {
                    return BadRequest(new RespuestaRequestDTO   
                    {
                        Exito = false, Mensaje = "El ambiente del XML no coincide con el ambiente solicitado."
                    });
                }

                // Validar permiso del ambiente
                if (!TienePermisoAmbiente(request.AmbienteSri))
                    return AmbienteNoAutorizado();

                string respuestaSri = await _sriService.EnviarDocumento(xmlFirmadoByte, request.AmbienteSri);
                ResultadoSriDTO resultado = _sriService.ProcesarRespuestaRecepcion(respuestaSri);

                return Ok(new RespuestaRequestDTO
                {
                    Exito = true,
                    Mensaje = "Respuesta de recepción del SRI procesada correctamente.",
                    Respuesta = JsonSerializer.Serialize(resultado)
                });
            }
            catch (FormatException)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = "El XML firmado no tiene un formato válido."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = ex.Message
                });
            }
        }

        [HttpPost("autorizacion")]
        public async Task<ActionResult<RespuestaRequestDTO>> Autorizacion([FromBody] AutorizacionDocDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.ClaveAcceso))
                    throw new ArgumentException("La clave de acceso es obligatoria.");

                if (!Enum.IsDefined(typeof(AmbienteSri), request.AmbienteSri))
                    throw new ArgumentException("El ambiente SRI no es válido.");

                // Validar permiso del ambiente
                if (!TienePermisoAmbiente(request.AmbienteSri))
                    return AmbienteNoAutorizado();

                string respuestaSri = await _sriService.AutorizarDocumento(request.ClaveAcceso, request.AmbienteSri);
                ResultadoSriDTO resultado = _sriService.ProcesarRespuestaAutorizacion(respuestaSri);

                return Ok(new RespuestaRequestDTO
                {
                    Exito = true,
                    Mensaje = "Respuesta de autorización del SRI procesada correctamente.",
                    Respuesta = JsonSerializer.Serialize(resultado)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new RespuestaRequestDTO
                {
                    Exito = false, Mensaje = ex.Message
                });
            }
        }

        #region Metodo privados
        private bool TienePermisoAmbiente(AmbienteSri ambiente)
        {
            string claimPermiso = ambiente switch
            {
                AmbienteSri.Prueba => "permite_pruebas",
                AmbienteSri.Produccion => "permite_produccion",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(claimPermiso))
                return false;

            bool.TryParse(User.FindFirst(claimPermiso)?.Value, out bool permitido);

            return permitido;
        }

        private static AmbienteSri ObtenerAmbienteXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
                throw new ArgumentException("El XML está vacío.");

            var documento = System.Xml.Linq.XDocument.Parse(xml);

            string? ambienteTexto = documento.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "ambiente") ?.Value.Trim();

            if (!int.TryParse(ambienteTexto, out int ambiente))
                throw new ArgumentException("No se pudo identificar el ambiente.");

            if (!Enum.IsDefined(typeof(AmbienteSri), ambiente))
                throw new ArgumentException("El ambiente declarado no es válido.");

            return (AmbienteSri)ambiente;
        }
        private ActionResult<RespuestaRequestDTO> AmbienteNoAutorizado()
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new RespuestaRequestDTO
                {
                    Exito = false,
                    Mensaje = "No tiene permisos para utilizar este ambiente."
                });
        }
        #endregion

    }
}
