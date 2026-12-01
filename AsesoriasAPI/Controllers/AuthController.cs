using System.Security.Claims;
using AsesoriasAPI.Services;
using AsesoriasCore.DTOs;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AsesoriasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AlumnoService service;
        private readonly TokenService tokens;
        private readonly LoginValidator validator;

        public AuthController(AlumnoService service, TokenService tokens, LoginValidator validator)
        {
            this.service = service;
            this.tokens = tokens;
            this.validator = validator;
        }

        //inicia sesion y regresa ek jwt y el refrsh
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var validationResult = validator.Validate(dto);
            if (validationResult.IsValid)
            {
                //se revisa que la matricula y la contasena vengan 
                var response = await service.Login(dto);
                if (response == null)
                    return BadRequest(new[] { "La matrícula o la contraseña son incorrectas." });

                return Ok(response);
            }
            return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
        }

        //cuando el jjwt vence, se cambia el refrsh token por nuevo jwt y tooken
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshRequestDTO dto)
        {
            var response = await tokens.RefrescarAsync(dto.RefreshToken);
            if (response == null)
                return Unauthorized(new[] { "El refresh token no es válido o expiró. Inicia sesión de nuevo." });

            return Ok(response);
        }

        //cierra sesion solo en este dispositivo revisa ese refresh token 
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshRequestDTO dto)
        {
            await tokens.LogoutAsync(dto.RefreshToken);
            return Ok();
        }

        /// Cierra todas las sesiones del alumno autenticado y si pide el jwt
        [Authorize]
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            // saca el id del alumno del token
            var claimId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (!int.TryParse(claimId?.Value, out var idAlumno))
                return Unauthorized();

            await tokens.LogoutTotalAsync(idAlumno);
            return Ok();
        }
    }
}
