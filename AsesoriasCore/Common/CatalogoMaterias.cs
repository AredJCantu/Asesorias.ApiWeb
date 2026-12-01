namespace AsesoriasCore.Common;

public static class CatalogoMaterias
{
    public static readonly IReadOnlyList<string> Todas = new List<string>
    {
        "Álgebra Lineal",
        "Bases de Datos",
        "Cálculo Diferencial",
        "Cálculo Integral",
        "Contabilidad Financiera",
        "Ecuaciones Diferenciales",
        "Estructuras de Datos",
        "Física I (Mecánica)",
        "Física II (Electromagnetismo)",
        "Fundamentos de Administración",
        "Fundamentos de Programación",
        "Inglés Técnico",
        "Microeconomía",
        "Probabilidad y Estadística",
        "Programación Orientada a Objetos",
        "Química General",
        "Redes de Computadoras",
    };

    public static bool Existe(string? nombre) => Normalizar(nombre) is not null;

     
    public static string? Normalizar(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return null;

        var buscado = nombre.Trim();
        return Todas.FirstOrDefault(m => string.Equals(m, buscado, StringComparison.OrdinalIgnoreCase));
    }
}
