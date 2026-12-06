using AsesoriasAPI.Repositories;
using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasAPI.Validators
{
    public class HorarioValidator : AbstractValidator<ValidarHorarioDTO>
    {
        private readonly AsesoriaRepository _asesorias;
        private readonly InscripcionRepository _inscripciones;

        public HorarioValidator(AsesoriaRepository asesorias, InscripcionRepository inscripciones)
        {
            _asesorias = asesorias;
            _inscripciones = inscripciones;

            RuleFor(x => x)
                .MustAsync(NoOfreceEnHorario)
                .WithMessage("Ya ofreces otra asesoría en esa misma fecha y hora.");

            RuleFor(x => x)
                .MustAsync(NoAsisteEnHorario)
                .WithMessage("Ya tienes una inscripción (pendiente o aceptada) en otra asesoría en esa misma fecha y hora.");
        }

        private async Task<bool> NoOfreceEnHorario(ValidarHorarioDTO dto, CancellationToken cancellationToken)
        {
            // Si devuelve true, significa que SÍ ofrece, por lo que retornamos lo contrario (!)
            return !await _asesorias.OfreceEnHorarioAsync(dto.UserId, dto.Fecha, dto.Hora, dto.ExcluirAsesoriaId);
        }

        private async Task<bool> NoAsisteEnHorario(ValidarHorarioDTO dto, CancellationToken cancellationToken)
        {
            // Si devuelve true, significa que SÍ asiste, por lo que retornamos lo contrario (!)
            return !await _inscripciones.AsisteEnHorarioAsync(dto.UserId, dto.Fecha, dto.Hora, dto.ExcluirAsesoriaId);
        }
    }
}
