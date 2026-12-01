using AsesoriasAPI.Repositories;
using FluentValidation;

namespace AsesoriasAPI.Validators
{
    public class RegistroValidator : AsesoriasCore.Validators.RegistroValidator
    {
        private readonly AlumnoRepository repository;

        public RegistroValidator(AlumnoRepository repository)
        {
            this.repository = repository;

            RuleFor(x => x.Matricula).Must(CheckDuplicate).WithMessage("Ya existe un alumno registrado con esa matrícula.");
        }

        private bool CheckDuplicate(string? matricula)
        {
            return !repository.MatriculaExists((matricula ?? "").Trim().ToUpperInvariant());
        }
    }
}
