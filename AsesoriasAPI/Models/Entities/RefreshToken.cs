namespace AsesoriasAPI.Models.Entities;

public partial class RefreshToken
{
    public int Id { get; set; }

    public int IdAlumno { get; set; }


    public string TokenHash { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }
    public DateTime FechaExpiracion { get; set; }

    public DateTime? FechaRevocacion { get; set; }

    public string? MotivoRevocacion { get; set; }

    public virtual Alumno IdAlumnoNavigation { get; set; } = null!;
}

public static class MotivoRevocacion
{
    public const string Rotado = "Rotado";
    public const string Logout = "Logout";
    public const string LogoutTotal = "LogoutTotal";
    public const string Reuso = "Reuso";
}
