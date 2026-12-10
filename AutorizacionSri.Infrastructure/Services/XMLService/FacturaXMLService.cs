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
    public class FacturaXMLService
    {
        public Task<string> GenerarFacturaXmlAsync(FacturaXMLDTO factura)
        {
            ValidarFactura(factura);

            var facturaXml = new FacturaXML
            {
                // info Tributaria
                InfoTributaria = new InfoTributaria
                {
                    Ambiente = (int)factura.Ambiente,
                    TipoEmision = 1,
                    RazonSocial = factura.Emisor.RazonSocial,
                    NombreComercial = factura.Emisor.NombreComercial,
                    Ruc = factura.Emisor.Ruc,
                    ClaveAcceso = factura.ClaveAcceso,
                    CodDoc = "01",
                    Estab = factura.Establecimiento.Codigo,
                    PtoEmi = factura.Establecimiento.PuntoEmision,
                    Secuencial = factura.Secuencial,
                    DirMatriz = factura.Emisor.DireccionMatriz,
                },
                // Info Factura
                InfoFactura = new InfoFactura
                {
                    FechaEmision = factura.FechaEmision.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    DirEstablecimiento = factura.Establecimiento.Direccion,
                    ObligadoContabilidad = factura.Emisor.ObligadoContabilidad ? "SI" : "NO",
                    TipoIdentificacionComprador = factura.Cliente.TipoIdentificacion,
                    RazonSocialComprador = factura.Cliente.RazonSocial,
                    IdentificacionComprador = factura.Cliente.Identificacion,
                    DireccionComprador = factura.Cliente.Direccion,
                    TotalSinImpuestos = FormatearDecimal(factura.TotalSinImpuestos),
                    TotalDescuento = FormatearDecimal(factura.TotalDescuento),
                    // Total con Impuestos
                    TotalConImpuestos = new TotalConImpuestos
                    {
                        TotalImpuesto = factura.TotalConImpuestos.Select(x => new TotalImpuesto
                        {
                            Codigo = x.Codigo,
                            CodigoPorcentaje = x.CodigoPorcentaje,
                            DescuentoAdicional = FormatearDecimal(x.DescuentoAdicional),
                            BaseImponible = FormatearDecimal(x.BaseImponible),
                            Valor = FormatearDecimal(x.Valor)
                        }).ToList()
                    },
                    Propina = FormatearDecimal(factura.Propina),
                    ImporteTotal = FormatearDecimal(factura.ImporteTotal),
                    Moneda = "DOLAR",
                    //Pagos
                    Pagos = new Pagos
                    {
                        Pago = factura.Pagos.Select(x => new Pago
                        {
                            FormaPago = x.FormaPago,
                            Total = FormatearDecimal(x.Total),
                            Plazo = x.Plazo.HasValue ? x.Plazo.Value.ToString(CultureInfo.InvariantCulture) : string.Empty,
                            UnidadTiempo = x.UnidadTiempo ?? string.Empty
                        }).ToList()
                    }
                },
                //Detalles
                Detalles = factura.Detalles.Select(x => new Detalle
                {
                    CodigoPrincipal = x.CodigoPrincipal,
                    CodigoAuxiliar = x.CodigoAuxiliar,
                    Descripcion = x.Descripcion,
                    Cantidad = FormatearDecimal(x.Cantidad),
                    PrecioUnitario = FormatearDecimal(x.PrecioUnitario),
                    Descuento = FormatearDecimal(x.Descuento),
                    PrecioTotalSinImpuesto = FormatearDecimal(x.PrecioTotalSinImpuesto),
                    //Impuestos detalle
                    Impuestos = new Impuestos
                    {
                        Impuesto = x.Impuestos.Select(i => new Impuesto
                        {
                            Codigo = i.Codigo,
                            CodigoPorcentaje = i.CodigoPorcentaje,
                            Tarifa = FormatearDecimal(i.Tarifa),
                            BaseImponible = FormatearDecimal(i.BaseImponible),
                            Valor = FormatearDecimal(i.Valor)
                        }).ToList()
                    },
                    //Det Adicionales
                    DetallesAdicionales = x.DetallesAdicionales.Any() ? new DetallesAdicionales
                    {
                        DetAdicional = x.DetallesAdicionales.Select(d => new DetAdicional
                        {
                            Nombre = d.Nombre,
                            Valor = d.Valor
                        }).ToList()
                    } : null
                }).ToList(),
                //Info Adicional
                InfoAdicional = factura.InformacionAdicional.Any() ? new InfoAdicional
                {
                    CampoAdicional = factura.InformacionAdicional.Select(x => new CampoAdicional
                    {
                        Nombre = x.Nombre,
                        Valor = x.Valor
                    }).ToList()
                } : null
            };

            return Task.FromResult(SerializarXml(facturaXml));
        }

        #region Metodos privados
        private static string SerializarXml(FacturaXML factura)
        {
            var serializer = new XmlSerializer(typeof(FacturaXML));

            var settings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                Indent = true,
                OmitXmlDeclaration = false
            };

            using var writer = new Utf8StringWriter(CultureInfo.InvariantCulture);
            using var xmlWriter = XmlWriter.Create(writer, settings);
            serializer.Serialize(xmlWriter, factura);

            return writer.ToString();
        }

        private static string FormatearDecimal(decimal valor)
        {
            return valor.ToString("F2", CultureInfo.InvariantCulture);
        }

        private static void ValidarFactura(FacturaXMLDTO factura)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));

            if (!Enum.IsDefined(typeof(AmbienteSri), factura.Ambiente))
                throw new ArgumentException("El ambiente SRI no es válido.");

            if (factura.Emisor == null)
                throw new ArgumentException("Debe especificar los datos del emisor.");

            if (factura.Establecimiento == null)
                throw new ArgumentException("Debe especificar los datos del establecimiento.");

            if (factura.Cliente == null)
                throw new ArgumentException("Debe especificar los datos del cliente.");

            if (string.IsNullOrWhiteSpace(factura.ClaveAcceso))
                throw new ArgumentException("La clave de acceso es obligatoria.");

            if (string.IsNullOrWhiteSpace(factura.Secuencial))
                throw new ArgumentException("El secuencial es obligatorio.");

            if (factura.Detalles == null || !factura.Detalles.Any())
                throw new ArgumentException("La factura debe contener al menos un detalle.");

            if (factura.Pagos == null || !factura.Pagos.Any())
                throw new ArgumentException("La factura debe contener al menos una forma de pago.");
        }
        #endregion

    }

}
