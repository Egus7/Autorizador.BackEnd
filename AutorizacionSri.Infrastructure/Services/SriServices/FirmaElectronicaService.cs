using AutorizacionSri.Application.Interfaces.ISri;
using FirmaXadesNetCore;
using FirmaXadesNetCore.Crypto;
using FirmaXadesNetCore.Signature.Parameters;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;

namespace AutorizacionSri.Infrastructure.Services.SriServices
{
    public class FirmaElectronicaService : IFirmaService
    {
        public DateTime ObtenerFechaExpiracion(byte[] certificadoBytes, string clave)
        {
            using var cert = X509CertificateLoader.LoadPkcs12(certificadoBytes, clave, 
                    X509KeyStorageFlags.Exportable);

            return cert.NotAfter;
        }

        public byte[] FirmarXml(string xml, byte[] certificadoBytes, string clave)
        {
            try
            {
                var xadesService = new XadesService();

                var cert = new X509Certificate2(certificadoBytes, clave,
                                                X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

                var parametros = new SignatureParameters
                {
                    SignaturePackaging = SignaturePackaging.ENVELOPED,
                    DataFormat = new DataFormat { MimeType = "text/xml" },
                    SigningDate = DateTime.Now,
                    Signer = new Signer(cert),
                    SignatureMethod = SignatureMethod.RSAwithSHA256,
                    DigestMethod = DigestMethod.SHA256
                };

                // Convertir el XML original a stream
                using var input = new MemoryStream(Encoding.UTF8.GetBytes(xml));
                var signedDoc = xadesService.Sign(input, parametros);

                var xmlDoc = signedDoc.Document; // XmlDocument firmado

                // Guardar el XML firmado en UTF-8
                using var ms = new MemoryStream();
                var settings = new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false), // UTF-8 sin BOM
                    Indent = true,
                    OmitXmlDeclaration = false
                };

                using (var writer = XmlWriter.Create(ms, settings))
                {
                    xmlDoc.Save(writer);
                }

                return ms.ToArray();
            }
            catch (CryptographicException)
            {
                throw new CryptographicException("Certificado inválido o contraseña incorrecta.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al firmar el XML: " + ex.Message);
            }
        }

    }
}
