using AutorizacionSri.Application.DTO;
using AutorizacionSri.Application.Interfaces;
using AutorizacionSri.Domain.Models;
using AutorizacionSri.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AutorizacionSri.Infrastructure.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly AutSriDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IActTokenService _actTokenService;

        public EmpresaService(AutSriDbContext context, ITokenService tokenService, IActTokenService actTokenService)
        {
            _context = context;
            _tokenService = tokenService;
            _actTokenService = actTokenService;
        }

        public async Task<List<Empresa>> ObtenerEmpresasAsync()
        {
            return await _context.Empresas.AsNoTracking().Include(c => c.Credenciales)
                .OrderBy(x => x.RazonSocial).ToListAsync();
        }

        public async Task<Empresa?> ObtenerEmpresaByIdAsync(Guid empresaId)
        {
            return await _context.Empresas.AsNoTracking().Include(c => c.Credenciales)
                .FirstOrDefaultAsync(x => x.Id == empresaId);
        }

        public async Task<CredencialGeneradaDTO> RegistrarEmpresaAsync(string ruc, string razonSocial, string nombreSistema,
            bool permitePruebas, bool permiteProduccion)
        {
            ruc = ruc.Trim();
            razonSocial = razonSocial.Trim();
            nombreSistema = nombreSistema.Trim();

            if (string.IsNullOrWhiteSpace(ruc) || ruc.Length != 13 || !ruc.All(char.IsDigit))
                throw new ArgumentException("El RUC debe contener 13 dígitos.");

            if (string.IsNullOrWhiteSpace(razonSocial))
                throw new ArgumentException("La razón social es obligatoria.");

            if (string.IsNullOrWhiteSpace(nombreSistema))
                throw new ArgumentException("El nombre del sistema es obligatorio.");

            if (!permitePruebas && !permiteProduccion)
                throw new ArgumentException("Debe habilitar al menos un ambiente.");

            var empresa = await _context.Empresas.FirstOrDefaultAsync(x => x.Ruc == ruc);
            // Si la empresa no existe, se crea una nueva
            if (empresa == null)
            {
                empresa = new Empresa
                {
                    Id = Guid.NewGuid(),
                    Ruc = ruc,
                    RazonSocial = razonSocial,
                    Activa = true
                };
                _context.Empresas.Add(empresa);
            } 
            else if (!empresa.Activa)
            {
                throw new InvalidOperationException("La empresa está inactiva.");
            }
            // Verificar si ya existe una integración con el mismo nombre de sistema para la empresa
            var existeIntegracion = await _context.Credenciales.AnyAsync(x => 
                x.EmpresaId == empresa.Id && x.NombreSistema == nombreSistema);

            if (existeIntegracion)
                throw new InvalidOperationException("Ya existe una credencial para este sistema.");
            // Generar token y hash
            string token = _tokenService.GenerarToken();
            string tokenHash = _tokenService.GenerarHash(token);
            // Crear la credencial
            var credencial = new Credencial
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresa.Id,
                NombreSistema = nombreSistema,
                TokenHash = tokenHash,
                Activa = true,
                PermitePruebas = permitePruebas,
                PermiteProduccion = permiteProduccion
            };

            _context.Credenciales.Add(credencial);
            // Guardar cambios en la base de datos
            await _context.SaveChangesAsync();

            // Notificar integracion
            bool actualizado = await _actTokenService.ActualizarTokenAsync(empresa.Ruc, token);
            if (!actualizado)
            {
                // La credencial ya quedó guardada, pero no seconfirmó la actualización.
                throw new InvalidOperationException("La empresa fue registrada, pero no se pudo actualizar el token en la integración.");
            }

            return new CredencialGeneradaDTO
            {
                EmpresaId = empresa.Id,
                CredencialId = credencial.Id,
                Ruc = empresa.Ruc,
                NombreSistema = credencial.NombreSistema,
                Token = token
            };
        }

        public async Task<CredencialGeneradaDTO?> RegenerarTokenAsync(Guid credencialId)
        {
            var credencial = await _context.Credenciales.Include(x => x.Empresa)
                .FirstOrDefaultAsync(x => x.Id == credencialId);

            if (credencial == null)
                return null;

            if (!credencial.Empresa.Activa)
                throw new InvalidOperationException("La empresa está inactiva.");

            if (!string.IsNullOrEmpty(credencial.TokenHash) && credencial.Activa)
                throw new InvalidOperationException("La credencial está activa y no ha sido revocada. No se puede regenerar el token.");

            string token = _tokenService.GenerarToken();

            credencial.TokenHash = _tokenService.GenerarHash(token);
            credencial.Activa = true;

            await _context.SaveChangesAsync();

            // Notificar integracion
            bool actualizado = await _actTokenService.ActualizarTokenAsync(credencial.Empresa.Ruc!, token);
            if (!actualizado)
            {
                // La credencial ya quedó guardada, pero no seconfirmó la actualización.
                throw new InvalidOperationException("La empresa fue registrada, pero no se pudo actualizar el token en la integración.");
            }

            return new CredencialGeneradaDTO
            {
                EmpresaId = credencial.EmpresaId,
                CredencialId = credencial.Id,
                Ruc = credencial.Empresa.Ruc,
                NombreSistema = credencial.NombreSistema,
                Token = token
            };

        }
        public async Task<bool> CambiarEstadoCredencialAsync(Guid credencialId, bool activa)
        {
            var credencial = await _context.Credenciales.Include(x => x.Empresa)
                .FirstOrDefaultAsync(x => x.Id == credencialId);

            if (credencial == null)
                throw new InvalidOperationException("Credencial no encontrada.");

            if (activa && !credencial.Empresa.Activa)
                throw new InvalidOperationException("La empresa está inactiva.");

            credencial.Activa = activa;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarPermisosCredencialAsync(Guid credencialId, bool permitePruebas, bool permiteProduccion)
        {
            if (!permitePruebas && !permiteProduccion)
                throw new ArgumentException("Debe habilitar al menos un ambiente.");

            var credencial = await _context.Credenciales.FirstOrDefaultAsync(x => x.Id == credencialId);

            if (credencial == null)
                return false;

            credencial.PermitePruebas = permitePruebas;
            credencial.PermiteProduccion = permiteProduccion;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RevocarCredencialAsync(Guid credencialId)
        {
            var credencial = await _context.Credenciales.FirstOrDefaultAsync(x => x.Id == credencialId);

            if (credencial == null)
                return false;

            credencial.TokenHash = string.Empty;
            credencial.Activa = false;

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
