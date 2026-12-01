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
                .MaximumLength(50).WithMessage("El nombre debe tener un máximo de 50 caracteres");

            RuleFor(x => x.Matricula)
                .NotEmpty().WithMessage("La matrícula es obligatoria")
                .Matches("^[A-Za-z0-9]{6,12}$").WithMessage("La matrícula debe tener de 6 a 12 letras o números");

            // La columna contrasenia es varchar(60) y guarda el HASH de BCrypt (60 caracteres);
            // la contraseña en claro puede ser más corta o más larga (BCrypt acepta hasta 72 bytes).
            RuleFor(x => x.Contrasenia)
                .NotEmpty().WithMessage("La contraseña es obligatoria")
                .MinimumLength(8).WithMessage("La contraseña debe tener un mínimo de 8 caracteres")
                .MaximumLength(50).WithMessage("La contraseña debe tener un máximo de 50 caracteres")
                .Matches("[A-Za-z]").WithMessage("La contraseña debe incluir al menos una letra")
                .Matches("[0-9]").WithMessage("La contraseña debe incluir al menos un número");

            RuleFor(x => x).Must(MustBeEqual).WithMessage("Las contraseñas no coinciden");
        }

        bool MustBeEqual(RegistroDTO dto)
        {
            if (dto.ConfirmarContrasenia is null)
            {
                return false;
            }

            return dto.ConfirmarContrasenia.Equals(dto.Contrasenia);
        }
    }
}
