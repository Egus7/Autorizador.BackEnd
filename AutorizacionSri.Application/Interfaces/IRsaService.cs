using System;

namespace AutorizacionSri.Application.Interfaces
{
    public interface IRsaService
    {
        string Encriptar(string texto);
        string Desencriptar(string textoCifrado);
    }
}
