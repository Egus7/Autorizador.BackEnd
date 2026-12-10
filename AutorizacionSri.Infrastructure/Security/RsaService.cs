using AutorizacionSri.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace AutorizacionSri.Infrastructure.Security
{
    public class RsaService : IRsaService
    {
        public class RsaOptions
        {
            public string PublicKey { get; set; } = string.Empty;
            public string PrivateKey { get; set; } = string.Empty;
        }

        private readonly string _publicKey;
        private readonly string _privateKey;

        public RsaService(IOptions<RsaOptions> options)
        {
            _publicKey = options.Value.PublicKey;
            if (string.IsNullOrWhiteSpace(_publicKey))
                throw new InvalidOperationException("La clave pública RSA no está configurada.");

            _privateKey = options.Value.PrivateKey;
            if (string.IsNullOrWhiteSpace(_privateKey))
                throw new InvalidOperationException("La clave privada RSA no está configurada.");
        }

        public string Encriptar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("El texto a cifrar es obligatorio.");

            using var rsa = RSA.Create();
            rsa.ImportFromPem(_publicKey);

            byte[] datos = Encoding.UTF8.GetBytes(texto);
            byte[] cifrados = rsa.Encrypt(datos, RSAEncryptionPadding.OaepSHA256);

            return Convert.ToBase64String(cifrados);
        }

        public string Desencriptar(string textoCifrado)
        {
            if (string.IsNullOrWhiteSpace(textoCifrado))
                throw new ArgumentException("El texto cifrado es obligatorio.");

            try
            {
                using var rsa = RSA.Create();
                rsa.ImportFromPem(_privateKey);

                byte[] datosCifrados = Convert.FromBase64String(textoCifrado);
                byte[] datosDescifrados = rsa.Decrypt(datosCifrados, RSAEncryptionPadding.OaepSHA256);

                return Encoding.UTF8.GetString(datosDescifrados);
            }
            catch (FormatException)
            {
                throw new CryptographicException("El texto cifrado no tiene un formato válido.");
            }
            catch (CryptographicException ex)
            {
                throw new CryptographicException($"No se pudo descifrar el texto: {ex.Message}");
            }
        }

    }
}
