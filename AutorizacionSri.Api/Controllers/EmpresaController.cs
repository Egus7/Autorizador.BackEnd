using AutorizacionSri.Api.Authentication;
using AutorizacionSri.Application.DTO;
using AutorizacionSri.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace AutorizacionSri.Api.Controllers
{
    [AdminAuthorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _empresaService;

        public EmpresaController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerEmpresas()
        {
            var empresas = await _empresaService.ObtenerEmpresasAsync();

            return Ok(empresas);
        }

        [HttpGet("{empresaId}")]
        public async Task<IActionResult> ObtenerEmpresaById(Guid empresaId)
        {
            var empresa = await _empresaService.ObtenerEmpresaByIdAsync(empresaId);
            
            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada." });

            return Ok(empresa);
        }

        [HttpPost("registrar")]
        public async Task<ActionResult<CredencialGeneradaDTO>> RegistrarEmpresa(string ruc, string razonSocial, string nombreSistema, 
                bool permitePruebas, bool permiteProduccion)
        {
            try 
            {
                var resultado = await _empresaService.RegistrarEmpresaAsync(ruc, razonSocial, nombreSistema, 
                        permitePruebas, permiteProduccion);

                return Ok(resultado);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
        }

        [HttpPost("regenerar-token/{credencialId:guid}")]
        public async Task<ActionResult<CredencialGeneradaDTO>> RegenerarToken(Guid credencialId)
        {
            try
            {
                var resultado = await _empresaService.RegenerarTokenAsync(credencialId);
                if (resultado == null)
                    return NotFound(new { mensaje = "Credencial no encontrada." });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("estado-credencial/{credencialId:guid}")]
        public async Task<IActionResult> CambiarEstadoCredencial(Guid credencialId, bool activa)
        {
            try
            {
                var resultado = await _empresaService.CambiarEstadoCredencialAsync(credencialId, activa);

                if (!resultado)
                    return NotFound(new { mensaje = "Credencial no encontrada." });

                return Ok(new { mensaje = "Estado de la credencial actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("permisos-credencial/{credencialId:guid}")]
        public async Task<IActionResult> ActualizarPermisosCredencial(Guid credencialId, bool permitePruebas, bool permiteProduccion)
        {
            try
            {
                var resultado = await _empresaService.ActualizarPermisosCredencialAsync(credencialId, permitePruebas, permiteProduccion);
                if (!resultado)
                    return NotFound(new { mensaje = "Credencial no encontrada." });

                return Ok(new { mensaje = "Permisos de la credencial actualizados correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("revocar-credencial/{credencialId:guid}")]
        public async Task<IActionResult> RevocarCredencial(Guid credencialId)
        {
            try
            {
                var resultado = await _empresaService.RevocarCredencialAsync(credencialId);

                if (!resultado)
                    return NotFound(new { mensaje = "Credencial no encontrada." });

                return Ok(new { mensaje = "Credencial revocada correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
