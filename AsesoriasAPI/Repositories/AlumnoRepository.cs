using AsesoriasAPI.Data;
using AsesoriasAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories
{
    public class AlumnoRepository : GenericRepository<Alumno>
    {
        public AlumnoRepository(AsesoriasContext context)
            : base(context)
        {
        }

        public bool MatriculaExists(string matricula)
        {
            return _dbSet.Any(x => x.Matricula == matricula);
        }

        // busca un alumno por su matrícula, se usa en el login
        public async Task<Alumno?> GetByMatriculaAsync(string matricula)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Matricula == matricula);
        }
    }
}
