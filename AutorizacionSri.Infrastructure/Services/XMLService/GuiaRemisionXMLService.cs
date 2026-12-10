using AutorizacionSri.Application.DTO.XML;
using AutorizacionSri.Domain.Models.XMLModels;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using static AutorizacionSri.Domain.Enum.Enums;
using static AutorizacionSri.Infrastructure.Services.XMLService.GenerarXmlService;

namespace AutorizacionSri.Infrastructure.Services.XMLService
{
    public class GuiaRemisionXMLService
    {
        public Task<string> GenerarGuiaRemisionXmlAsync(GuiaRemisionXmlDTO guiaRemision)
        {
            ValidarGuiaRemision(guiaRemision);

            var guiaRemisionXml = new GuiaRemisionXML
            {
                //Info tributaria
                InfoTributaria = new InfoTributaria
                {
                    Ambiente = (int)guiaRemision.Ambiente,
                    TipoEmision = 1,
                    RazonSocial = guiaRemision.Emisor.RazonSocial,
                    NombreComercial = guiaRemision.Emisor.NombreComercial,
                    Ruc = guiaRemision.Emisor.Ruc,
                    ClaveAcceso = guiaRemision.ClaveAcceso,
                    CodDoc = "06",
                    Estab = guiaRemision.Establecimiento.Codigo,
                    PtoEmi = guiaRemision.Establecimiento.PuntoEmision,
                    Secuencial = guiaRemision.Secuencial,
                    DirMatriz = guiaRemision.Emisor.DireccionMatriz,
                },
                //Info guia remision
                InfoGuiaRemision = new InfoGuiaRemision
                {
                    DirEstablecimiento = guiaRemision.Establecimiento.Direccion,
                    DirPartida = guiaRemision.PuntoPartida,
                    RazonSocialTransportista = guiaRemision.RazonSocialTransportista,
                    TipoIdentificacionTransportista = guiaRemision.TipoIdentificacionTransportista,
                    RucTransportista = guiaRemision.RucTransportista,
                    ObligadoContabilidad = guiaRemision.Emisor.ObligadoContabilidad ? "SI" : "NO",
                    FechaIniTransporte = guiaRemision.FechaInicioTransporte.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    FechaFinTransporte = guiaRemision.FechaFinTransporte.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    Placa = guiaRemision.Placa,
                },
                // Destinatarios
                Destinatarios = guiaRemision.Destinatarios.Select(d => new Destinatario
                {
                    IdentificacionDestinatario = d.IdentificacionDestinatario,
                    RazonSocialDestinatario = d.RazonSocialDestinatario,
                    DirDestinatario = d.DireccionDestinatario,
                    MotivoTraslado = d.MotivoTraslado,
                    CodEstabDestino = d.CodigoEstablecimientoDestino,
                    Ruta = d.Ruta!,
                    // Documento de sustento: solo cuando existe
                    CodDocSustento = d.CodigoDocumentoSustento,
                    NumDocSustento = d.NumeroDocumentoSustento,
                    NumAutDocSustento = d.NumeroAutorizacionDocumentoSustento,
                    FechaEmisionDocSustento = d.FechaEmisionDocumentoSustento?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    // Detalles
                    Detalles = d.Detalles.Select(det => new DetalleGR
                    {
                        CodigoInterno = det.CodigoInterno,
                        Descripcion = det.Descripcion,
                        Cantidad = det.Cantidad.ToString("F2", CultureInfo.InvariantCulture),
                    }).ToList()
                }).ToList(),
                //Info Adicional
                InfoAdicional = guiaRemision.InformacionAdicional.Any() ? new InfoAdicional
                {
                    CampoAdicional = guiaRemision.InformacionAdicional.Select(x => new CampoAdicional
                    {
                        Nombre = x.Nombre,
                        Valor = x.Valor
                    }).ToList()
                } : null
            };
            
            return Task.FromResult(SerializarXml(guiaRemisionXml));
        }

        #region Metodos privados
        private static string SerializarXml(GuiaRemisionXML guiaRemision)
        {
            var serializer = new XmlSerializer(typeof(GuiaRemisionXML));

            var settings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                Indent = true,
                OmitXmlDeclaration = false
            };

            using var writer = new Utf8StringWriter(CultureInfo.InvariantCulture);
            using var xmlWriter = XmlWriter.Create(writer, settings);
            serializer.Serialize(xmlWriter, guiaRemision);

            return writer.ToString();
        }

        private static void ValidarGuiaRemision(GuiaRemisionXmlDTO guiaRemision)
        {
            if (guiaRemision == null)
                throw new ArgumentNullException(nameof(guiaRemision));

            if (!Enum.IsDefined(typeof(AmbienteSri), guiaRemision.Ambiente))
                throw new ArgumentException("El ambiente SRI no es válido.");

            if (guiaRemision.Emisor == null)
                throw new ArgumentException("Debe especificar los datos del emisor.");

            if (guiaRemision.Establecimiento == null)
                throw new ArgumentException("Debe especificar los datos del establecimiento.");

            if (guiaRemision.Cliente == null)
                throw new ArgumentException("Debe especificar los datos del cliente.");

            if (string.IsNullOrWhiteSpace(guiaRemision.ClaveAcceso))
                throw new ArgumentException("La clave de acceso es obligatoria.");

            if (string.IsNullOrWhiteSpace(guiaRemision.Secuencial))
                throw new ArgumentException("El secuencial es obligatorio.");

            if (guiaRemision.Destinatarios == null || !guiaRemision.Destinatarios.Any())
                throw new ArgumentException("La guía de remisión debe contener al menos un destinatario.");
            // Validar cada destinatario y sus detalles
            foreach (var destinatario in guiaRemision.Destinatarios)
            {
                if (destinatario.Detalles == null || !destinatario.Detalles.Any())
                    throw new ArgumentException("Cada destinatario debe contener al menos un detalle.");

                bool tieneSustento = !string.IsNullOrWhiteSpace(destinatario.CodigoDocumentoSustento);

                if (tieneSustento && (string.IsNullOrWhiteSpace(destinatario.NumeroDocumentoSustento) || 
                    string.IsNullOrWhiteSpace(destinatario.NumeroAutorizacionDocumentoSustento) || 
                    destinatario.FechaEmisionDocumentoSustento == null))
                {
                    throw new ArgumentException("El documento de sustento debe contener número, autorización y fecha de emisión.");
                }
            }
        }

        #endregion

    }
}
