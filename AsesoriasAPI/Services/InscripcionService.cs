using AsesoriasAPI.Mappers;
using AsesoriasAPI.Models.Entities;
using AsesoriasAPI.Repositories;
using AsesoriasAPI.Validators;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Services;


public class InscripcionService
{
    private readonly InscripcionRepository _repository;
    private readonly AsesoriaRepository _asesorias;
    private readonly HorarioValidator _horarioValidator;

    public InscripcionService(InscripcionRepository repository, AsesoriaRepository asesorias, HorarioValidator horarios)
    {
        _repository = repository;
        _asesorias = asesorias;
        _horarioValidator = horarios;
    }


    public async Task<List<InscripcionDTO>> GetAgendaAsync(int user)
    {
        var entities = await _repository.GetByAlumnoAsync(user);

        return entities
            .OrderBy(i => i.IdAsesoriaNavigation.Fecha)
            .ThenBy(i => i.IdAsesoriaNavigation.Hora)
            .Select(entity => entity.ToDTO())
            .ToList();
    }


    public async Task<InscripcionDTO?> PedirLugarAsync(int idAsesoria, int user)
    {
        var asesoria = await _asesorias.GetConInscripcionesAsync(idAsesoria);

        if (asesoria == null)
        {
            return null;
        }

        // 1) No pedir lugar en la propia asesoría.
        if (asesoria.IdTutor == user)
        {
            throw new ApiValidationException("No puedes pedir lugar en tu propia asesoría.");
        }

        // 2) No pedir lugar dos veces en la misma.
        if (asesoria.Inscripcion.Any(i => i.IdAlumno == user))
        {
            throw new ApiValidationException("Ya solicitaste lugar en esta asesoría.");
        }

        // 3) Solo en asesorías Publicadas (con lugar) y que aún no empiezan.
        if (asesoria.Estado == EstadoAsesoria.Llena)
        {
            throw new ApiValidationException("La asesoría ya no tiene lugares disponibles.");
        }

        if (asesoria.Estado != EstadoAsesoria.Publicada)
        {
            throw new ApiValidationException($"La asesoría está {asesoria.Estado.ToLowerInvariant()} y ya no admite solicitudes.");
        }

        if (!Horario.EsFuturo(asesoria.Fecha, asesoria.Hora, DateTime.Now))
        {
            throw new ApiValidationException("La asesoría ya comenzó o ya pasó.");
        }


        var validacionHorario = await _horarioValidator.ValidateAsync(new ValidarHorarioDTO
        {
            UserId = user,
            Fecha = asesoria.Fecha,
            Hora = asesoria.Hora,
            ExcluirAsesoriaId = 0 // O el ID de la asesoría si estás editando
        });
        if (!validacionHorario.IsValid)
        {
            // Lanza la excepción con los errores que acumuló FluentValidation
            throw new ApiValidationException((List<string>)validacionHorario.Errors.Select(e => e.ErrorMessage));
        }

        var entity = new Inscripcion
        {
            IdAlumno = user,
            IdAsesoria = asesoria.Id,
            Estado = EstadoInscripcion.Pendiente
        };

        await _repository.AddAsync(entity);

        return (await _repository.GetDetalleAsync(entity.Id))!.ToDTO();
    }


    public async Task<AlumnosInscritosDTO?> AceptarAsync(int id, int user)
    {
        var entity = await _repository.GetParaGestionAsync(id);

        if (entity == null || entity.IdAsesoriaNavigation.IdTutor != user)
        {
            return null;
        }

        Ciclos.VerificarInscripcion(entity.Estado, EstadoInscripcion.Aceptada);

        var asesoria = entity.IdAsesoriaNavigation;

        if (asesoria.Estado == EstadoAsesoria.Llena)
        {
            throw new ApiValidationException("El cupo está lleno: no se pueden aceptar más solicitudes.");
        }

        if (asesoria.Estado != EstadoAsesoria.Publicada)
        {
            throw new ApiValidationException($"La asesoría está {asesoria.Estado.ToLowerInvariant()}: no se pueden aceptar solicitudes.");
        }

        var aceptadas = asesoria.Inscripcion.Count(i => i.Estado == EstadoInscripcion.Aceptada);

        if (aceptadas >= asesoria.Cupo)
        {
            throw new ApiValidationException("El cupo está lleno: no se pueden aceptar más solicitudes.");
        }

        entity.Estado = EstadoInscripcion.Aceptada;
        AsesoriaService.RecalcularLlena(asesoria, aceptadas + 1);

        await _repository.SaveChangesAsync();

        return entity.ToAlumnoInscritoDTO();
    }


    public async Task<AlumnosInscritosDTO?> RechazarAsync(int id, int user)
    {
        var entity = await _repository.GetParaGestionAsync(id);

        if (entity == null || entity.IdAsesoriaNavigation.IdTutor != user)
        {
            return null;
        }

        Ciclos.VerificarInscripcion(entity.Estado, EstadoInscripcion.Rechazada);

        entity.Estado = EstadoInscripcion.Rechazada;

        await _repository.SaveChangesAsync();

        return entity.ToAlumnoInscritoDTO();
    }


    public async Task<InscripcionDTO?> CancelarAsync(int id, int user)
    {
        var entity = await _repository.GetParaGestionAsync(id);

        if (entity == null || entity.IdAlumno != user) // cada alumno solo toca sus propias solicitudes
        {
            return null;
        }

        Ciclos.VerificarInscripcion(entity.Estado, EstadoInscripcion.Cancelada);

        var asesoria = entity.IdAsesoriaNavigation;

        if (!EstadoAsesoria.EsActiva(asesoria.Estado))
        {
            throw new ApiValidationException($"La asesoría está {asesoria.Estado.ToLowerInvariant()}: tu solicitud ya no se puede cancelar.");
        }

        entity.Estado = EstadoInscripcion.Cancelada;

        var aceptadas = asesoria.Inscripcion.Count(i => i.Estado == EstadoInscripcion.Aceptada);
        AsesoriaService.RecalcularLlena(asesoria, aceptadas);

        await _repository.SaveChangesAsync();

        return (await _repository.GetDetalleAsync(entity.Id))!.ToDTO();
    }
    public async Task<DetallesInscripcionDTO?> GetInscripcionByIdAsync(int id, int user)
    {
        // 1. Buscamos la inscripción con sus dependencias
        var entity = await _repository.GetDetalleAsync(id);

        // 2. Verificamos que exista y que pertenezca al usuario
        if (entity == null || entity.IdAlumno != user)
        {
            return null;
        }

        // 3. Usamos el mapper
        return entity.ToDetallesDTO();
    }  


}
