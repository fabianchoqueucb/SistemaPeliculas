using FluentValidation;
using SistemaPeliculas.Core.DTOs;

namespace SistemaPeliculas.Services.Validators
{
    public class ActualizarAwardDtoValidator : AbstractValidator<AwardDto>
    {
        private readonly string[] Results = { "Nominado", "Ganador" };

        public ActualizarAwardDtoValidator()
        {
            // Para actualización, el ID es obligatorio
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El ID del premio es obligatorio y debe ser mayor que cero.");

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
