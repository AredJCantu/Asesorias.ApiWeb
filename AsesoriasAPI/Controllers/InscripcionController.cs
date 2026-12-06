using AsesoriasAPI.Services;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AsesoriasAPI.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class InscripcionController : ControllerBase
{
    private readonly InscripcionService _service;

    public InscripcionController(InscripcionService service)
    {
        _service = service;
    }
    //sacar el id del alumno q viene dentro del token 
    private int GetUserId()
    {
        var claimId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
        int.TryParse(claimId?.Value, out int userId);
        return userId;
    }

    /// Pedir lugar en una asesoría (queda Pendiente)
    [HttpPost("asesorias/{idAsesoria:int}/solicitudes")]
    public async Task<IActionResult> PedirLugar(int idAsesoria)
    {
        try
        {
            var data = await _service.PedirLugarAsync(idAsesoria, GetUserId());

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }

    //mi agenda de solo misn solicirudes y como van 
    [HttpGet("solicitudes/mias")]
    public async Task<ActionResult<List<InscripcionDTO>>> GetAgenda()
    {
        var data = await _service.GetAgendaAsync(GetUserId());
        return Ok(data);
    }

    /// aceptar una solicitud (solo el tutor de la asesoría). El id es el de la solicitud
    /// Cambíe el post por un put, ya que se módifica la solicitud del usuario, no se agrega una nueva (Aceptar,rechazar,Cancelar)
    [HttpPut("solicitudes/{id:int}/aceptar")]
    public async Task<IActionResult> Aceptar(int id)
    {
        try
        {
            var data = await _service.AceptarAsync(id, GetUserId());

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }

    /// rechazar una solicitud
    [HttpPut("solicitudes/{id:int}/rechazar")]
    public async Task<IActionResult> Rechazar(int id)
    {
        try
        {
            var data = await _service.RechazarAsync(id, GetUserId());

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }

    //el alumno cancela su pripia solicitud
    [HttpPut("solicitudes/{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        try
        {
            var data = await _service.CancelarAsync(id, GetUserId());

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }

    /// Obtiene los detalles completos de una solicitud específica
    [HttpGet("solicitudes/{id:int}")]
    public async Task<IActionResult> GetInscripcionById(int id)
    {
        try
        {
            // Nota: Asegúrate de tener este método en tu InscripcionService del backend.
            // Debería buscar la solicitud por ID, verificar que pertenezca al alumno (GetUserId)
            // y devolver un DetallesInscripcionDTO con los datos de la Asesoría.
            var data = await _service.GetInscripcionByIdAsync(id, GetUserId());

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }
}
