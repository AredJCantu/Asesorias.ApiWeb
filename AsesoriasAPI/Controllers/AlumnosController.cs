using AsesoriasAPI.Services;
using AsesoriasAPI.Validators;
using AsesoriasCore.DTOs;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace AsesoriasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnosController : ControllerBase
    {
        public AlumnosController(AlumnoService service, RegistroValidator createValidator)
        {
            Service = service;
            CreateValidator = createValidator;
        }

        public AlumnoService Service { get; }
        public RegistroValidator CreateValidator { get; }
        // registra un alumno nuevo, no necesita estar logueado
        [HttpPost]
        public async Task<IActionResult> Post(RegistroDTO dto)
        {
            //primero se revusan las reglas 
            var validationResult = CreateValidator.Validate(dto);
            if (validationResult.IsValid)
            {
                // si todo bien se guarda el alumno y se regresa
                var result = await Service.Register(dto);
                return Ok(result);
            }
            // si hay errores se regresan los mensajes con un 400
            return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
        }
    }
}
