using AutorizacionSri.Application.DTO;
using AutorizacionSri.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutorizacionSri.Application.Interfaces
{
    public interface IEmpresaService
    {
        Task<List<Empresa>> ObtenerEmpresasAsync();
        Task<Empresa?> ObtenerEmpresaByIdAsync(Guid empresaId);
        Task<CredencialGeneradaDTO> RegistrarEmpresaAsync(string ruc, string razonSocial, string nombreSistema, 
            bool permitePruebas, bool permiteProduccion);

        Task<CredencialGeneradaDTO?> RegenerarTokenAsync(Guid credencialId);
        Task<bool> CambiarEstadoCredencialAsync(Guid credencialId, bool activa);
        Task<bool> ActualizarPermisosCredencialAsync(Guid credencialId, bool permitePruebas, bool permiteProduccion);
        Task<bool> RevocarCredencialAsync(Guid credencialId);
    }
}
