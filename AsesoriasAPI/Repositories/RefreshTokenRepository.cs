using AsesoriasAPI.Data;
using AsesoriasAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsesoriasAPI.Repositories
{
    public class RefreshTokenRepository : GenericRepository<RefreshToken>
    {
        public RefreshTokenRepository(AsesoriasContext context) : base(context)
        {
            
        }
        public async Task<RefreshToken?> GetToken(string token)
        {
            return await _dbSet
                .Include(x => x.IdAlumnoNavigation)
                .FirstOrDefaultAsync(x => x.TokenHash == token);
        }
        public async Task<RefreshToken?> GetByHashAsync(string hash)
        {
            return await _dbSet
                .Include(x => x.IdAlumnoNavigation)
                .FirstOrDefaultAsync(x => x.TokenHash == hash);
        }

        /// Tokens del alumno que siguen activos (sin revocar y sin vencer). Quedan rastreados para revocarlos
        public async Task<List<RefreshToken>> GetActivosAsync(int idAlumno, DateTime ahoraUtc)
        {
            return await _dbSet
                .Where(x => x.IdAlumno == idAlumno && x.FechaRevocacion == null && x.FechaExpiracion > ahoraUtc)
                .ToListAsync();
        }
    }
}
