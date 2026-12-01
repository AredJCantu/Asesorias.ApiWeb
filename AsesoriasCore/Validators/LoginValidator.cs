using AsesoriasCore.DTOs;
using FluentValidation;

namespace AsesoriasCore.Validators
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Matricula).NotEmpty().WithMessage("Escriba la matrícula");

            RuleFor(x => x.Contrasenia).NotEmpty().WithMessage("Escriba la contraseña");
        }
    }
}
