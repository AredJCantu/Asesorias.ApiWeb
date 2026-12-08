using AsesoriasCore.DTOs;
using FluentValidation;
using System;

namespace AsesoriasCore.Validators
{
    public abstract class AsesoriasValidatorBase<T> : AbstractValidator<T> where T : CreateEditAsesoriaDTO
    {
        protected AsesoriasValidatorBase()
        {
            RuleLevelCascadeMode = CascadeMode.Continue;

            RuleFor(x => x.Materia)
                .NotEmpty().WithMessage("Especifique una materia.")
                .MaximumLength(100).WithMessage("La materia no puede exceder los 100 caracteres.");

            RuleFor(x => x.Fecha)
                .NotNull().WithMessage("La Fecha no debe estar vacía.")
                .Must(x => x <= DateOnly.FromDateTime(DateTime.Today.AddMonths(6))).WithMessage("No puedes crear asesorías con más de 6 meses de anticipación.");

            RuleFor(x => x.Cupo)
                .InclusiveBetween(5, 50).WithMessage("El cupo debe ser entre 5 y 50 alumnos como máximo.");

            RuleFor(x => x.Lugar)
                .NotEmpty().WithMessage("Especifique un lugar para la asesoría.")
                .MaximumLength(100).WithMessage("El lugar no puede exceder los 100 caracteres.");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("Especifique una Descripción válida.")
                .MaximumLength(500).WithMessage("La descripción no puede exceder los 500 caracteres.");

            RuleFor(x => x.Hora)
                .NotNull().WithMessage("Especifique la hora.")
                .InclusiveBetween(0, 23).WithMessage("La hora debe estar en formato militar (entre 0 y 23).");
            RuleFor(x => x)
                .Must(CheckFechaHoraFutura)
                .WithMessage("La fecha y hora seleccionadas ya pasaron. Debes elegir un horario en el futuro.")
                .When(x => x.Fecha.HasValue && x.Hora.HasValue); 
        }

        private bool CheckFechaHoraFutura(T dto)
        {
            if (!dto.Fecha.HasValue || !dto.Hora.HasValue)
                return true; 

            var fechaHoraSeleccionada = dto.Fecha.Value.ToDateTime(new TimeOnly(dto.Hora.Value, 0));

            return fechaHoraSeleccionada >= DateTime.Now;
        }
    }
}