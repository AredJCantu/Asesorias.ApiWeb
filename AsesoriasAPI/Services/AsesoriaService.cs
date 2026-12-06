using AsesoriasAPI.Mappers;
using AsesoriasAPI.Models.Entities;
using AsesoriasAPI.Repositories;
using AsesoriasAPI.Validators;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Services;

public class AsesoriaService
{
    private readonly AsesoriaRepository _repository;
    private readonly HorarioValidator _horarios;

    public AsesoriaService(AsesoriaRepository repository, HorarioValidator horarios)
    {
        _repository = repository;
        _horarios = horarios;
    }

    // asesorías disponibles, se pueden filtrar por materia y fecha
    public async Task<List<AsesoriaDTO>> GetDisponiblesAsync(int user, string? materia, DateOnly? fecha)
    {
        var entities = await _repository.GetDisponiblesAsync(user, materia, fecha);

        return entities.Select(entity => entity.ToDTO(user)).ToList();
    }

    // mis aserosrias que ofrezco con las solicitudes de los alumnos
    public async Task<List<DetallesAsesoriaTutorDTO>> GetOfrecidasAsync(int user)
    {
        var entities = await _repository.GetOfrecidasAsync(user);

        return entities.Select(entity => entity.ToDetallesTutorDTO(user)).ToList();
    }


    // detalle de una asesoría la lista de alumnos solo la ve el tutor
    public async Task<DetallesAsesoriaDTO?> GetByIdAsync(int id, int user)
    {
        var entity = await _repository.GetDetalleAsync(id);

        if (entity == null)
        {
            return null;
        }

        return entity.ToDetallesDTO(user);
    }



    public async Task<DetallesAsesoriaDTO> CreateAsync(CreateEditAsesoriaDTO dto, int user)
    {
        // No publicar dos asesorías a la misma hora, ni publicar si ya asiste a otra a esa hora.
      
        var res =await _horarios.ValidateAsync(
            new ValidarHorarioDTO()
            {
                Fecha=dto.Fecha!.Value,
                Hora=dto.Hora!.Value,
                UserId=user,
                ExcluirAsesoriaId=0
            }
            );
        if (!res.IsValid)
        {
            // Lanza la excepción con los errores que acumuló FluentValidation
            throw new ApiValidationException(res.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var entity = dto.ToEntity();
        entity.IdTutor = user; // siempre el alumno del token

        await _repository.AddAsync(entity);

        return (await GetByIdAsync(entity.Id, user))!;
    }

    // edita una asesoría, solo su tutor y solo si sigue activa (Publicada o Llena)
    // si ya hay solicitudes no deja cambiar materia, fecha ni hora
    // el cupo no puede quedar menor a los alumnos ya aceptados
    public async Task<DetallesAsesoriaDTO?> UpdateAsync(int id, CreateEditAsesoriaDTO dto, int user)
    {
        var entity = await _repository.GetConInscripcionesAsync(id);

        if (entity == null || entity.IdTutor != user)
        {
            return null;
        }
        // si ya está cancelada o realizada no se puede editar
        if (!EstadoAsesoria.EsActiva(entity.Estado))
        {
            throw new ApiValidationException($"Una asesoría {entity.Estado.ToLowerInvariant()} ya no se puede modificar.");
        }

        var fecha = dto.Fecha!.Value;
        var hora = dto.Hora!.Value;
        var materia = CatalogoMaterias.Normalizar(dto.Materia)!;
        var vigentes = entity.Inscripcion.Count(i => EstadoInscripcion.EsVigente(i.Estado));
        var aceptadas = entity.Inscripcion.Count(i => i.Estado == EstadoInscripcion.Aceptada);

        var cambiaHorario = entity.Fecha != fecha || entity.Hora != hora;
        var cambiaMateria = !string.Equals(entity.Materia, materia, StringComparison.OrdinalIgnoreCase);

        if ((cambiaHorario || cambiaMateria) && vigentes > 0)
        {
            throw new ApiValidationException(
                "No puedes cambiar la materia, la fecha o la hora mientras haya solicitudes pendientes o aceptadas. " +
                "Cancela la asesoría y publica una nueva.");
        }

        if (dto.Cupo < aceptadas)
        {
            throw new ApiValidationException($"El cupo no puede ser menor a los {aceptadas} alumno(s) ya aceptado(s).");
        }

        // si cambia el horario se revisa que no choque con otra asesoría
        if (cambiaHorario)
        {
            var res = await _horarios.ValidateAsync(
            new ValidarHorarioDTO()
            {
                Fecha = dto.Fecha!.Value,
                Hora = dto.Hora!.Value,
                UserId = user,
                ExcluirAsesoriaId = entity.Id
            }
            );
            if (!res.IsValid)
            {
                // Lanza la excepción con los errores que acumuló FluentValidation
                throw new ApiValidationException(res.Errors.Select(e => e.ErrorMessage).ToList());
            }  
        }

        dto.UpdateEntity(entity);
        // por si el nuevo cupo la llena o la libera
        RecalcularLlena(entity, aceptadas);

        await _repository.SaveChangesAsync();

        return await GetByIdAsync(entity.Id, user);
    }

    // el tutor cancela su asesoría, aunque ya tenga alumnos aceptados
    // la asesoría pasa a Cancelada y sus solicitudes pasan a CanceladaPorTutor
    // no se borra nada, el alumno la sigue viendo en su agenda con ese estado
    public async Task<DetallesAsesoriaDTO?> CancelAsync(int id, int user)
    {
        var entity = await _repository.GetConInscripcionesAsync(id);

        if (entity == null || entity.IdTutor != user)
        {
            return null;
        }

        Ciclos.VerificarAsesoria(entity.Estado, EstadoAsesoria.Cancelada);

        foreach (var inscripcion in entity.Inscripcion.Where(i => EstadoInscripcion.EsVigente(i.Estado)))
        {
            Ciclos.VerificarInscripcion(inscripcion.Estado, EstadoInscripcion.CanceladaPorTutor);
            inscripcion.Estado = EstadoInscripcion.CanceladaPorTutor;
        }

        entity.Estado = EstadoAsesoria.Cancelada;

        await _repository.SaveChangesAsync();

        return await GetByIdAsync(entity.Id, user);
    }


    public async Task<DetallesAsesoriaDTO?> MarkAsDoneAsync(int id, int user)
    {
        var entity = await _repository.GetConInscripcionesAsync(id);

        if (entity == null || entity.IdTutor != user)
        {
            return null;
        }

        Ciclos.VerificarAsesoria(entity.Estado, EstadoAsesoria.Realizada);

        foreach (var inscripcion in entity.Inscripcion.Where(i => i.Estado == EstadoInscripcion.Pendiente))
        {
            Ciclos.VerificarInscripcion(inscripcion.Estado, EstadoInscripcion.Rechazada);
            inscripcion.Estado = EstadoInscripcion.Rechazada;
        }

        entity.Estado = EstadoAsesoria.Realizada;

        await _repository.SaveChangesAsync();

        return await GetByIdAsync(entity.Id, user);
    }

    // pone la asesoría como Llena o Publicada según los aceptados y el cupo
    internal static void RecalcularLlena(Asesoria entity, int aceptadas)
    {
        if (!EstadoAsesoria.EsActiva(entity.Estado))
        {
            return;
        }

        var objetivo = aceptadas >= entity.Cupo ? EstadoAsesoria.Llena : EstadoAsesoria.Publicada;

        if (objetivo == entity.Estado)
        {
            return;
        }

        Ciclos.VerificarAsesoria(entity.Estado, objetivo);
        entity.Estado = objetivo;
    }
}
