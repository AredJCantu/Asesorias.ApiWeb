using AsesoriasAPI.Repositories;
using AsesoriasCore.Common;

namespace AsesoriasAPI.Services;


public class HorarioService
{
    private readonly AsesoriaRepository _asesorias;
    private readonly InscripcionRepository _inscripciones;

    public HorarioService(AsesoriaRepository asesorias, InscripcionRepository inscripciones)
    {
        _asesorias = asesorias;
        _inscripciones = inscripciones;
    }


    public async Task VerificarSinEmpalmeAsync(int userId, DateOnly fecha, int hora, int excluirAsesoriaId = 0)
    {
        if (await _asesorias.OfreceEnHorarioAsync(userId, fecha, hora, excluirAsesoriaId))
        {
            throw new ApiValidationException("Ya ofreces otra asesoría en esa misma fecha y hora.");
        }

        if (await _inscripciones.AsisteEnHorarioAsync(userId, fecha, hora, excluirAsesoriaId))
        {
            throw new ApiValidationException(
                "IA"+
                "Ya tienes una inscripción (pendiente o aceptada) en otra asesoría en esa misma fecha y hora.");
        }
    }
}
