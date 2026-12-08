using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators
{
    public class RegistroValidator : AbstractValidator<RegistroDTO>
    {
        public RegistroValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
                .MaximumLength(50).WithMessage("El nombre debe tener un máximo de 50 caracteres")
                // Opcional: Evitar que pongan números en el nombre
                .Matches(@"^[a-zA-ZÀ-ÿ\s]+$").WithMessage("El nombre solo debe contener letras y espacios.");

            RuleFor(x => x.Matricula)
                .NotEmpty().WithMessage("La matrícula es obligatoria")
                .Matches("^[A-Za-z0-9]{6,12}$").WithMessage("La matrícula debe tener de 6 a 12 letras o números");

            RuleFor(x => x.Contrasenia)
                .NotEmpty().WithMessage("La contraseña es obligatoria")
                .MinimumLength(8).WithMessage("La contraseña debe tener un mínimo de 8 caracteres")
                .MaximumLength(50).WithMessage("La contraseña debe tener un máximo de 50 caracteres")
                .Matches("[A-Za-z]").WithMessage("La contraseña debe incluir al menos una letra")
                .Matches("[0-9]").WithMessage("La contraseña debe incluir al menos un número");

            RuleFor(x => x.ConfirmarContrasenia)
                .NotEmpty().WithMessage("Debe confirmar la contraseña");

            RuleFor(x => x)
                .Must(MustBeEqual).WithMessage("Las contraseñas no coinciden");
        }

        bool MustBeEqual(RegistroDTO dto)
        {
            if (string.IsNullOrEmpty(dto.ConfirmarContrasenia))
            {
                return true; // El error de vacío ya lo maneja la regla de arriba, no necesitamos duplicarlo aquí.
            }

            return dto.ConfirmarContrasenia.Equals(dto.Contrasenia);
        }
    }
}