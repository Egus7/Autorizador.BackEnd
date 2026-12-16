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
    public class NotaDebitoXMLService
    {
        public Task<string> GenerarNotaDebitoXmlAsync(NotaDebitoXMLDTO notaDebito)
        {
            ValidarNotaDebito(notaDebito);

            var notaDebitoXml = new NotaDebitoXML
            {
                // info Tributaria
                InfoTributaria = new InfoTributaria
                {
                    Ambiente = (int)notaDebito.Ambiente,
                    TipoEmision = 1,
                    RazonSocial = notaDebito.Emisor.RazonSocial,
                    NombreComercial = notaDebito.Emisor.NombreComercial,
                    Ruc = notaDebito.Emisor.Ruc,
                    ClaveAcceso = notaDebito.ClaveAcceso,
                    CodDoc = "05",
                    Estab = notaDebito.Establecimiento.Codigo,
                    PtoEmi = notaDebito.Establecimiento.PuntoEmision,
                    Secuencial = notaDebito.Secuencial,
                    DirMatriz = notaDebito.Emisor.DireccionMatriz,
                },
                // Info NotaDebito
                InfoNotaDebito = new InfoNotaDebito
                {
                    FechaEmision = notaDebito.FechaEmision.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    DirEstablecimiento = notaDebito.Establecimiento.Direccion,                   
                    TipoIdentificacionComprador = notaDebito.Cliente.TipoIdentificacion,
                    RazonSocialComprador = notaDebito.Cliente.RazonSocial,
                    IdentificacionComprador = notaDebito.Cliente.Identificacion,
                    ObligadoContabilidad = notaDebito.Emisor.ObligadoContabilidad ? "SI" : "NO",
                    CodDocModificado = notaDebito.CodDocModificado,
                    NumDocModificado = notaDebito.NumDocModificado,
                    FechaEmisionDocSustento = notaDebito.FechaEmisionDocSustento.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    TotalSinImpuestos = FormatearDecimal(notaDebito.TotalSinImpuestos),
                    // Impuestos
                    Impuestos = new Impuestos
                    {
                        Impuesto = notaDebito.Impuestos.Select(i => new Impuesto
                        {
                            Codigo = i.Codigo,
                            CodigoPorcentaje = i.CodigoPorcentaje,
                            Tarifa = FormatearDecimal(i.Tarifa),
                            BaseImponible = FormatearDecimal(i.BaseImponible),
                            Valor = FormatearDecimal(i.Valor)
                        }).ToList()
                    },
                    ValorTotal = FormatearDecimal(notaDebito.ValorTotal),
                    // Pagos
                    //Pagos = new Pagos
                    //{
                    //    Pago = notaDebito.Pagos.Select(x => new Pago
                    //    {
                    //        FormaPago = x.FormaPago,
                    //        Total = FormatearDecimal(x.Total),
                    //        Plazo = x.Plazo.HasValue ? x.Plazo.Value.ToString(CultureInfo.InvariantCulture) : string.Empty,
                    //        UnidadTiempo = x.UnidadTiempo ?? string.Empty
                    //    }).ToList()
                    //}
                },
                // Motivos
                Motivos = notaDebito.Motivos.Select(x => new Motivo
                {
                    Razon = x.Razon,
                    Valor = FormatearDecimal(x.Valor)
                }).ToList(),
                //Info Adicional
                InfoAdicional = notaDebito.InformacionAdicional.Any() ? new InfoAdicional
                {
                    CampoAdicional = notaDebito.InformacionAdicional.Select(x => new CampoAdicional
                    {
                        Nombre = x.Nombre,
                        Valor = x.Valor
                    }).ToList()
                } : null
            };

            return Task.FromResult(SerializarXml(notaDebitoXml));
        }

        #region Metodos privados
        private static string SerializarXml(NotaDebitoXML notaDebito)
        {
            var serializer = new XmlSerializer(typeof(NotaDebitoXML));

            var settings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                Indent = true,
                OmitXmlDeclaration = false
            };

            using var writer = new Utf8StringWriter(CultureInfo.InvariantCulture);
            using var xmlWriter = XmlWriter.Create(writer, settings);
            serializer.Serialize(xmlWriter, notaDebito);

            return writer.ToString();
        }

        private static string FormatearDecimal(decimal valor)
        {
            return valor.ToString("F2", CultureInfo.InvariantCulture);
        }

        private static void ValidarNotaDebito(NotaDebitoXMLDTO notaDebito)
        {
            if (notaDebito == null)
                throw new ArgumentNullException(nameof(notaDebito));

            if (!Enum.IsDefined(typeof(AmbienteSri), notaDebito.Ambiente))
                throw new ArgumentException("El ambiente SRI no es válido.");

            if (notaDebito.Emisor == null)
                throw new ArgumentException("Debe especificar los datos del emisor.");

            if (notaDebito.Establecimiento == null)
                throw new ArgumentException("Debe especificar los datos del establecimiento.");

            if (notaDebito.Cliente == null)
                throw new ArgumentException("Debe especificar los datos del cliente.");

            if (string.IsNullOrWhiteSpace(notaDebito.ClaveAcceso))
                throw new ArgumentException("La clave de acceso es obligatoria.");

            if (string.IsNullOrWhiteSpace(notaDebito.Secuencial))
                throw new ArgumentException("El secuencial es obligatorio.");

            if (notaDebito.Motivos == null || !notaDebito.Motivos.Any())
                throw new ArgumentException("La nota de débito debe contener al menos un detalle de motivo.");

            //if (notaDebito.Pagos == null || !notaDebito.Pagos.Any())
            //    throw new ArgumentException("La nota de débito debe contener al menos una forma de pago.");
        }
        #endregion
    }
}
