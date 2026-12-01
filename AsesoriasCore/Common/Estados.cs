namespace AsesoriasCore.Common;


public static class EstadoAsesoria
{
    public const string Publicada = "Publicada";
    public const string Llena = "Llena";
    public const string Realizada = "Realizada";
    public const string Cancelada = "Cancelada";

    private static readonly Dictionary<string, string[]> Permitidas = new()
    {
        [Publicada] = [Llena, Realizada, Cancelada],
        [Llena] = [Publicada, Realizada, Cancelada],
        [Realizada] = [],
        [Cancelada] = [],
    };

    public static bool PuedeTransicionar(string desde, string hacia) =>
        Permitidas.TryGetValue(desde, out var destinos) && destinos.Contains(hacia);


    public static bool EsActiva(string estado) => estado == Publicada || estado == Llena;
}
public static class EstadoInscripcion
{
    public const string Pendiente = "Pendiente";
    public const string Aceptada = "Aceptada";
    public const string Rechazada = "Rechazada";
    public const string Cancelada = "Cancelada";
    public const string CanceladaPorTutor = "CanceladaPorTutor";

    private static readonly Dictionary<string, string[]> Permitidas = new()
    {
        [Pendiente] = [Aceptada, Rechazada, Cancelada, CanceladaPorTutor],
        [Aceptada] = [Cancelada, CanceladaPorTutor],
        [Rechazada] = [],
        [Cancelada] = [],
        [CanceladaPorTutor] = [],
    };

    public static bool PuedeTransicionar(string desde, string hacia) =>
        Permitidas.TryGetValue(desde, out var destinos) && destinos.Contains(hacia);


    public static bool EsVigente(string estado) => estado == Pendiente || estado == Aceptada;
}


public static class Relacion
{
    public const string Oferente = "Oferente";
    public const string Solicitante = "Solicitante";
    public const string Ninguna = "Ninguna";
}


public static class Ciclos
{
    public static void VerificarAsesoria(string desde, string hacia)
    {
        if (!EstadoAsesoria.PuedeTransicionar(desde, hacia))
            throw new ApiValidationException($"Una asesoría '{desde}' no puede pasar a '{hacia}'.");
    }

    public static void VerificarInscripcion(string desde, string hacia)
    {
        if (!EstadoInscripcion.PuedeTransicionar(desde, hacia))
            throw new ApiValidationException($"Una inscripción '{desde}' no puede pasar a '{hacia}'.");
    }
}
