namespace AutorizacionSri.Application.Interfaces.ISri
{
    public interface IFirmaService
    {
        DateTime ObtenerFechaExpiracion(byte[] certificadoBytes, string clave);
        byte[] FirmarXml(string xml, byte[] certificadoBytes, string clave);
    }
}
