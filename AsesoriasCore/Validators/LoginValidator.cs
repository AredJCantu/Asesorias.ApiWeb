using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Matricula)
                .NotEmpty().WithMessage("Escriba la matrícula")
                .MaximumLength(20).WithMessage("Formato de matrícula inválido.");

            RuleFor(x => x.Contrasenia)
                .NotEmpty().WithMessage("Escriba la contraseña")
                .MaximumLength(72).WithMessage("La contraseña no puede exceder los 72 caracteres.");
        }
    }
}