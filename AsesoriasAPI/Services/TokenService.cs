using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AsesoriasAPI.Models.Entities;
using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace AsesoriasAPI.Services
{

    public class TokenService
    {
        private readonly RefreshTokenRepository _repo;
        private readonly IConfiguration _configuration;

        public TokenService(RefreshTokenRepository repo, IConfiguration configuration)
        {
            _repo = repo;
            _configuration = configuration;
        }

        // días del refresh token
        private int DiasRefresh =>
            int.TryParse(_configuration["JwtSettings:RefreshTokenDays"], out var d) && d > 0 ? d : 7;

        // tokens al iniciar sesion
        public async Task<LoginResponseDTO> CrearSesionAsync(Alumno alumno)
        {
            var refresh = await CrearRefreshAsync(alumno.Id);
            return new LoginResponseDTO { Jwt = GenerarJwt(alumno), RefreshToken = refresh };
        }

        // cambia un refresh token por un par nuevo
        public async Task<LoginResponseDTO?> RefrescarAsync(string? refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return null;

            var actual = await _repo.GetByHashAsync(Hash(refreshToken));
            if (actual == null) return null;

            var ahora = DateTime.UtcNow;

            if (actual.FechaRevocacion != null)
            {
                // reuso de un token ya cambiado se cierran todas las sesiones
                if (actual.MotivoRevocacion == MotivoRevocacion.Rotado)
                    await RevocarTodosAsync(actual.IdAlumno, MotivoRevocacion.Reuso);

                return null;
            }

            if (actual.FechaExpiracion <= ahora) return null;

            // revoca el viejo y crea el nuevo
            actual.FechaRevocacion = ahora;
            actual.MotivoRevocacion = MotivoRevocacion.Rotado;
            var nuevo = await CrearRefreshAsync(actual.IdAlumno);

            return new LoginResponseDTO { Jwt = GenerarJwt(actual.IdAlumnoNavigation), RefreshToken = nuevo };
        }

        // cierra sesión en un dispositivo
        public async Task LogoutAsync(string? refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return;

            var rt = await _repo.GetByHashAsync(Hash(refreshToken));
            if (rt == null || rt.FechaRevocacion != null) return;

            rt.FechaRevocacion = DateTime.UtcNow;
            rt.MotivoRevocacion = MotivoRevocacion.Logout;
            await _repo.SaveChangesAsync();
        }

        // cierra sesión en todos los dispositivos
        public Task LogoutTotalAsync(int idAlumno) => RevocarTodosAsync(idAlumno, MotivoRevocacion.LogoutTotal);

        // revoca los tokens activos del alumno
        private async Task RevocarTodosAsync(int idAlumno, string motivo)
        {
            var ahora = DateTime.UtcNow;
            var activos = await _repo.GetActivosAsync(idAlumno, ahora);
            foreach (var t in activos)
            {
                t.FechaRevocacion = ahora;
                t.MotivoRevocacion = motivo;
            }
            await _repo.SaveChangesAsync();
        }

        // crea el refresh token y guarda su hash
        private async Task<string> CrearRefreshAsync(int idAlumno)
        {
            var token = Base64Url(RandomNumberGenerator.GetBytes(64));
            var ahora = DateTime.UtcNow;

            await _repo.AddAsync(new RefreshToken
            {
                IdAlumno = idAlumno,
                TokenHash = Hash(token),
                FechaCreacion = ahora,
                FechaExpiracion = ahora.AddDays(DiasRefresh)
            });

            return token;
        }

        // arma el jwt 
        private string GenerarJwt(Alumno alumno)
        {
            var jwt = _configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, alumno.Id.ToString()),
                new Claim(ClaimTypes.Name, alumno.Nombre)
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        private static string Hash(string token)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

        private static string Base64Url(byte[] bytes)
            => Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}