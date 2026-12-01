using AsesoriasAPI.Mappers;
using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Services
{
    public class AlumnoService
    {
        private readonly TokenService _tokens;

        public AlumnoService(AlumnoRepository repo, TokenService tokens)
        {
            Repository = repo;
            _tokens = tokens;
        }

        public AlumnoRepository Repository { get; }

        // registra un alumno nuevo, cualquiera se puede registrar
        public async Task<AlumnoDTO> Register(RegistroDTO dto)
        {
            // la contraseña se guarda encriptada
            dto.Contrasenia = BCrypt.Net.BCrypt.HashPassword(dto.Contrasenia);

            // se guarda y se regresa el alumno sin la contraseña
            var result = await Repository.AddAsync(dto.ToEntity());
            return result.ToDTO();
        }

        // revisa matrícula y contraseña si están bien regresa el jwt y el refresh token
        // si algo está mal regresa null
        public async Task<LoginResponseDTO?> Login(LoginDTO dto)
        {
            var matricula = (dto.Matricula ?? "").Trim().ToUpperInvariant();
            var alumno = await Repository.GetByMatriculaAsync(matricula);
            if (alumno == null)
                return null;
            // compara la contraseña escrita con la encriptada de la base
            if (!BCrypt.Net.BCrypt.Verify(dto.Contrasenia, alumno.Contrasenia))
                return null;

            return await _tokens.CrearSesionAsync(alumno);
        }
    }
}
