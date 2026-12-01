namespace AsesoriasCore.Common;

public static class Horario
{
   
    public static bool EsFuturo(DateOnly fecha, int hora, DateTime ahora)
    {
        var hoy = DateOnly.FromDateTime(ahora);
        return fecha > hoy || (fecha == hoy && hora > ahora.Hour);
    }
}
