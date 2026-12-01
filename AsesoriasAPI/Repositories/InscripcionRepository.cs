using AsesoriasAPI.Data;
using AsesoriasAPI.Models.Entities;
using AsesoriasCore.Common;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories;

public class InscripcionRepository : GenericRepository<Inscripcion>
{
    public InscripcionRepository(AsesoriasContext context)
        : base(context)
    {
    }


    public async Task<List<Inscripcion>> GetByAlumnoAsync(int userId)
    {
        return await _dbSet.Include(i => i.IdAsesoriaNavigation).ThenInclude(a => a.IdTutorNavigation)
            .Include(i => i.IdAsesoriaNavigation).ThenInclude(a => a.Inscripcion)
            .Where(i => i.IdAlumno == userId)
            .ToListAsync();
    }

    // una inscripción con su asesoria , tutor e inscripcionesar 
    public async Task<Inscripcion?> GetDetalleAsync(int id)
    {
        return await _dbSet
            .Include(i => i.IdAsesoriaNavigation).ThenInclude(a => a.IdTutorNavigation)
            .Include(i => i.IdAsesoriaNavigation).ThenInclude(a => a.Inscripcion)
            .FirstOrDefaultAsync(i => i.Id == id);
    }


    public async Task<Inscripcion?> GetParaGestionAsync(int id)
    {
        return await _dbSet
            .Include(i => i.IdAlumnoNavigation)
            .Include(i => i.IdAsesoriaNavigation).ThenInclude(a => a.Inscripcion)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    /// ¿Ya asiste el alumno  a otra asesoría no cancelada en esa fecha y hora?
    public async Task<bool> AsisteEnHorarioAsync(int userId, DateOnly fecha, int hora, int excluirAsesoriaId)
    {
        return await _dbSet.AnyAsync(i =>
            i.IdAlumno == userId &&
            (i.Estado == EstadoInscripcion.Pendiente || i.Estado == EstadoInscripcion.Aceptada) &&
            i.IdAsesoria != excluirAsesoriaId &&
            i.IdAsesoriaNavigation.Fecha == fecha && i.IdAsesoriaNavigation.Hora == hora &&
            i.IdAsesoriaNavigation.Estado != EstadoAsesoria.Cancelada);
    }
}
