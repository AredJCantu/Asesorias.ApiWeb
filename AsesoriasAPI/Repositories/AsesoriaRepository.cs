using AsesoriasAPI.Data;
using AsesoriasAPI.Models.Entities;
using AsesoriasCore.Common;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories;

public class AsesoriaRepository : GenericRepository<Asesoria>
{
    public AsesoriaRepository(AsesoriasContext context)
        : base(context)
    {
    }

    // asesorías que se pueden pedir ya sean publicadas, q no han pasado y que no son mias 
    // se puede filtrar por materia y por fecha
    public async Task<List<Asesoria>> GetDisponiblesAsync(int userId, string? materia, DateOnly? fecha)
    {
        var ahora = DateTime.Now;
        var hoy = DateOnly.FromDateTime(ahora);
        var horaActual = ahora.Hour;

        var query = _dbSet
           .Include(a => a.IdTutorNavigation)
           .Include(a => a.Inscripcion)
           .Where(a => a.Estado == EstadoAsesoria.Publicada
                       && a.IdTutor != userId
                       
                       );

        //var query = _dbSet
        //    .Include(a => a.IdTutorNavigation)
        //    .Include(a => a.Inscripcion)
        //    .Where(a => a.Estado == EstadoAsesoria.Publicada
        //                && a.IdTutor != userId
        //                // fecha futura, o de hoy pero con hora que aún no llega
        //                && (a.Fecha > hoy || (a.Fecha == hoy && a.Hora > horaActual)));

        if (!string.IsNullOrWhiteSpace(materia))
        {
            var buscada = materia.Trim();
            query = query.Where(a => a.Materia == buscada);
        }

        if (fecha.HasValue)
        {
            query = query.Where(a => a.Fecha == fecha.Value);
        }
        return await query
            .OrderByDescending(a => a.Fecha)
            .OrderBy(a => a.Hora)
            .ToListAsync();
    }

    //las asesorías que ofrece el alumno con sus inscripciones y los alumnos que las hicieron
    public async Task<List<Asesoria>> GetOfrecidasAsync(int userId)
    {
        return await _dbSet
            .Include(a => a.IdTutorNavigation)
            .Include(a => a.Inscripcion).ThenInclude(i => i.IdAlumnoNavigation)
            .Where(a => a.IdTutor == userId)
            .OrderBy(a => a.Fecha)
            .ThenBy(a => a.Hora)
            .ToListAsync();
    }


    public async Task<Asesoria?> GetDetalleAsync(int id)
    {
        return await _dbSet
            .Include(a => a.IdTutorNavigation)
            .Include(a => a.Inscripcion).ThenInclude(i => i.IdAlumnoNavigation)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // con rastreo, para poder modificar la asesoría y sus inscripciones y guardar todo junto
    public async Task<Asesoria?> GetConInscripcionesAsync(int id)
    {
        return await _dbSet
            .Include(a => a.Inscripcion)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // revisa si el alumno ya ofrece otra asesoría a esa misma fecha y hora 
    public async Task<bool> OfreceEnHorarioAsync(int userId, DateOnly fecha, int hora, int excluirId)
    {
        return await _dbSet.AnyAsync(a =>
            a.IdTutor == userId &&
            a.Fecha == fecha && a.Hora == hora &&
            a.Estado != EstadoAsesoria.Cancelada &&
            // excluye la asesoría que se está editando
            a.Id != excluirId);
    }
}
