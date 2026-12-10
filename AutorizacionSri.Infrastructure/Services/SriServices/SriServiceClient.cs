using AutorizacionSri.Application.DTO;
using AutorizacionSri.Application.Interfaces.ISri;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using static AutorizacionSri.Domain.Enum.Enums;

namespace AutorizacionSri.Infrastructure.Services.SriServices
{
    public class SriServiceClient : ISRIService
    {
        private readonly HttpClient _httpClient;
        public SriServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        #region URLs SRI
        private const string RecepcionPruebas = "https://celcer.sri.gob.ec/comprobantes-electronicos-ws/RecepcionComprobantesOffline";
        private const string AutorizacionPruebas = "https://celcer.sri.gob.ec/comprobantes-electronicos-ws/AutorizacionComprobantesOffline";

        private const string RecepcionProduccion = "https://cel.sri.gob.ec/comprobantes-electronicos-ws/RecepcionComprobantesOffline";
        private const string AutorizacionProduccion = "https://cel.sri.gob.ec/comprobantes-electronicos-ws/AutorizacionComprobantesOffline";

        #endregion

        private static void ValidarAmbiente(AmbienteSri ambiente)
        {
            if (!Enum.IsDefined(typeof(AmbienteSri), ambiente))
                throw new ArgumentException("Ambiente SRI no válido.");
        }

        #region RECEPCION
        public async Task<string> EnviarDocumento(byte[] xmlFirmado, AmbienteSri ambiente)
        {
            ValidarAmbiente(ambiente);

            if (xmlFirmado == null || xmlFirmado.Length == 0)
                throw new ArgumentException("El XML firmado está vacío.");

            string url = ambiente == AmbienteSri.Produccion ? RecepcionProduccion : RecepcionPruebas;
            string xmlBase64 = Convert.ToBase64String(xmlFirmado);

            string soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ec=""http://ec.gob.sri.ws.recepcion"">
                    <soapenv:Header/>
                    <soapenv:Body>
                        <ec:validarComprobante>
                            <xml>{xmlBase64}</xml>
                        </ec:validarComprobante>
                    </soapenv:Body>
                </soapenv:Envelope>";

            var content = new StringContent(soapRequest, Encoding.UTF8);
            content.Headers.ContentType = new MediaTypeHeaderValue("text/xml")
            {
                CharSet = "utf-8"
            };

            using var response = await _httpClient.PostAsync(url, content);
            // Respuesta del SRI
            string responseXml = await response.Content.ReadAsStringAsync();
            // Validar respuesta HTTP
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Error HTTP del SRI: {response.StatusCode}");

            return responseXml;
        }
        #endregion

        #region AUTORIZACION

        public async Task<string> AutorizarDocumento(string claveAcceso, AmbienteSri ambiente)
        {
            ValidarAmbiente(ambiente);

            if (string.IsNullOrWhiteSpace(claveAcceso))
                throw new ArgumentException("La clave de acceso es obligatoria.");

            string url = ambiente == AmbienteSri.Produccion ? AutorizacionProduccion : AutorizacionPruebas;

            string soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:aut=""http://ec.gob.sri.ws.autorizacion"">
                    <soapenv:Header/>
                    <soapenv:Body>
                        <aut:autorizacionComprobante>
                            <claveAccesoComprobante>{System.Security.SecurityElement.Escape(claveAcceso)}</claveAccesoComprobante>
                        </aut:autorizacionComprobante>
                    </soapenv:Body>
                </soapenv:Envelope>";

            string ultimaRespuesta = string.Empty;

            for (int intento = 1; intento <= 3; intento++)
            {
                var content = new StringContent(soapRequest, Encoding.UTF8);

                content.Headers.ContentType = new MediaTypeHeaderValue("text/xml")
                {
                    CharSet = "utf-8"
                };

                using var response = await _httpClient.PostAsync(url, content);
                // Respuesta del SRI
                string responseXml = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException($"Error HTTP del SRI: {response.StatusCode}");

                ultimaRespuesta = responseXml;
                // Validar respuesta del SRI
                var doc = XDocument.Parse(responseXml);
                var estado = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == "estado")?.Value;
                if (estado == "AUTORIZADO" || estado == "NO AUTORIZADO")
                    return responseXml;

                if (intento < 3)
                    await Task.Delay(2000);
            }

            return ultimaRespuesta;
        }
        #endregion

        #region RESPUESTAS
        public ResultadoSriDTO ProcesarRespuestaRecepcion(string xml)
        {
            var resultado = new ResultadoSriDTO();

            if (string.IsNullOrWhiteSpace(xml))
            {
                resultado.Mensajes.Add("No se recibió respuesta de recepción del SRI.");
                return resultado;
            }

            try
            {
                var doc = XDocument.Parse(xml);

                string estado = doc.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "estado")?.Value ?? string.Empty;

                resultado.EstadoRecepcion = estado;
                var mensajes = doc.Descendants().Where(x => x.Name.LocalName == "mensaje");
                resultado.Mensajes.AddRange(ExtraerMensajesDesdeElementos(mensajes));
                resultado.Exito = estado.Equals("RECIBIDA", StringComparison.OrdinalIgnoreCase);

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Mensajes.Add("Error al procesar respuesta de recepción del SRI: " + ex.Message);
                return resultado;
            }
        }

        public ResultadoSriDTO ProcesarRespuestaAutorizacion(string xml)
        {
            var resultado = new ResultadoSriDTO();

            if (string.IsNullOrWhiteSpace(xml))
            {
                resultado.Mensajes.Add("No se recibió respuesta de autorización del SRI.");
                return resultado;
            }

            try
            {
                var doc = XDocument.Parse(xml);
                var nodo = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == "autorizacion");
                if (nodo == null)
                {
                    resultado.Mensajes.Add("No se encontró autorización en la respuesta del SRI.");
                    return resultado;
                }

                string estado = nodo.Elements()
                    .FirstOrDefault(x => x.Name.LocalName == "estado")?.Value ?? string.Empty;

                resultado.EstadoAutorizacion = estado;
                resultado.Exito = estado.Equals("AUTORIZADO", StringComparison.OrdinalIgnoreCase);
                // Extraer fecha y número de autorización
                string? fecha = nodo.Elements().FirstOrDefault(x => x.Name.LocalName == "fechaAutorizacion")?.Value;
                if (DateTime.TryParse(fecha, out var fechaAutorizacion))
                    resultado.FechaAutorizacion = fechaAutorizacion;

                resultado.NumeroAutorizacion = nodo.Elements().FirstOrDefault(x => x.Name.LocalName == "numeroAutorizacion")?.Value;
                // El comprobante contiene el XML autorizado por el SRI.
                var xmlAut = doc.ToString();
                resultado.XmlAutorizado = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlAut));
                
                if (!resultado.Exito)
                {
                    var mensajes = nodo.Descendants().Where(x => x.Name.LocalName == "mensaje");
                    resultado.Mensajes.AddRange(ExtraerMensajesDesdeElementos(mensajes));
                }
                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Mensajes.Add("Error al procesar respuesta del SRI: " + ex.Message);
                return resultado;
            }
        }

        private static List<string> ExtraerMensajesDesdeElementos(IEnumerable<XElement> elementos)
        {
            var mensajes = new List<string>();

            foreach (var elemento in elementos)
            {
                string mensaje = elemento.Elements()
                    .FirstOrDefault(x => x.Name.LocalName == "mensaje")?.Value.Trim() ?? string.Empty;

                string adicional = elemento.Elements()
                    .FirstOrDefault(x => x.Name.LocalName == "informacionAdicional")?.Value.Trim() ?? string.Empty;

                string identificador = elemento.Elements()
                    .FirstOrDefault(x => x.Name.LocalName == "identificador")?.Value.Trim() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(identificador))
                    mensaje = $"{identificador}: {mensaje}";

                if (!string.IsNullOrWhiteSpace(adicional))
                    mensaje += " | " + adicional;

                if (!string.IsNullOrWhiteSpace(mensaje))
                    mensajes.Add(mensaje);
            }

            return mensajes;
        }
        #endregion

    }
}
