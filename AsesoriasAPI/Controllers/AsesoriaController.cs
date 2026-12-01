using AsesoriasAPI.Services;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AsesoriasAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/asesorias")]
public class AsesoriaController : ControllerBase
{
    private readonly AsesoriaService _service;
    private readonly CreateEditAsesoriaValidator _validator;

    public AsesoriaController(AsesoriaService service, CreateEditAsesoriaValidator validator)
    {
        _service = service;
        _validator = validator;
    }
    //saca el id de alumno q viene dentro del token 
    private int GetUserId()
    {
        
        var claimId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
        int.TryParse(claimId?.Value, out int userId);
        return userId;
    }

    // lista las asesorias disponibles se puede filtrar por materia y fecha
    [HttpGet]
    public async Task<ActionResult<List<AsesoriaDTO>>> GetDisponibles([FromQuery] string? materia, [FromQuery] DateOnly? fecha)
    {
        var data = await _service.GetDisponiblesAsync(GetUserId(), materia, fecha);
        return Ok(data);
    }

    // las asesoruas que yo ofrezco  con sus solicitudes
    [HttpGet("ofrecidas")]
    public async Task<ActionResult<List<DetallesAsesoriaTutorDTO>>> GetOfrecidas()
    {
        var data = await _service.GetOfrecidasAsync(GetUserId());
        return Ok(data);
    }
    //bucsra una asesesoria por id 
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _service.GetByIdAsync(id, GetUserId());

        if (data == null)
        {
            return NotFound();
        }

        return Ok(data);
    }

    // publica una asesoría nueva, el tutor es el del token

    [HttpPost]
    public async Task<IActionResult> Create(CreateEditAsesoriaDTO dto)
    {
        // se validan los datos antes de guardar
        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));
        }

        try
        {
            var nueva = await _service.CreateAsync(dto, GetUserId());
            return Ok(nueva);
        }
        catch (ApiValidationException ex)
        {
            return BadRequest(ex.Errores);
        }
    }


    // edita una asesoriaq solo la puede editar su tutor
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateEditAsesoriaDTO dto)
    {
        var validation = await _validator.ValidateAsync(dto);

        if (!validation.IsValid)
        {
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage).ToArray());
        }

        try
        {
            var data = await _service.UpdateAsync(id, dto, GetUserId());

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

    [HttpPut("{id:int}/cancelar")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var data = await _service.CancelAsync(id, GetUserId());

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
    //Cambié en post a put en cancelar y realizada
    [HttpPut("{id:int}/realizada")]
    public async Task<IActionResult> MarkAsDone(int id)
    {
        try
        {
            var data = await _service.MarkAsDoneAsync(id, GetUserId());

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
