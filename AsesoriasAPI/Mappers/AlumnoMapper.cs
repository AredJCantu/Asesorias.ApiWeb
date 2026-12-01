using AsesoriasAPI.Models.Entities;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers
{
    public static class AlumnoMapper
    {

        public static AlumnoDTO ToDTO(this Alumno entity)
        {
            return new AlumnoDTO
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Matricula = entity.Matricula
            };
        }

        public static Alumno ToEntity(this RegistroDTO dto)
        {
            return new Alumno
            {
                Nombre = (dto.Nombre ?? "").Trim(),
                Matricula = (dto.Matricula ?? "").Trim().ToUpperInvariant(),
                Contrasenia = dto.Contrasenia ?? ""
            };
        }
    }
}
