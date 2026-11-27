using FluentValidation;
using SistemaPeliculas.Core.DTOs;

namespace SistemaPeliculas.Services.Validators
{
    public class CrearAwardDtoValidator : AbstractValidator<AwardDto>
    {
        private readonly string[] Results = { "Nominado", "Ganador" };

        public CrearAwardDtoValidator()
        {
            // Para creación, el ID no debería enviarse o debería ser 0
            RuleFor(x => x.Id)
                .Equal(0).When(x => x.Id != 0)
                .WithMessage("El ID debe ser 0 o no enviarse para registrar un premio.");

            RuleFor(x => x.AwardName)
                .NotEmpty().WithMessage("El nombre del premio es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre del premio no puede exceder los 100 caracteres.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("La categoría es obligatoria.")
                .MaximumLength(100).WithMessage("La categoría no puede exceder los 100 caracteres.");

            RuleFor(x => x.Year)
                .GreaterThan(0).WithMessage("El año es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("El ID de la película es obligatorio y debe ser mayor que cero.");

            // Validación para ActorId (opcional)
            RuleFor(x => x.ActorId)
                .GreaterThan(0).When(x => x.ActorId != null)
                .WithMessage("El ID del actor debe ser mayor que cero.");

            RuleFor(x => x.Result)
                .NotEmpty().WithMessage("El resultado es obligatorio.")
                .Must(BeAValidResult).WithMessage("El resultado debe ser Nominado o Ganador.");
        }

        private bool BeAValidResult(string result) => Results.Contains(result);
    }
}
