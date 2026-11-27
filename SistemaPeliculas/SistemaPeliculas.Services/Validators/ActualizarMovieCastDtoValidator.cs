using FluentValidation;
using SistemaPeliculas.Core.DTOs;

namespace SistemaPeliculas.Services.Validators
{
    public class ActualizarMovieCastDtoValidator : AbstractValidator<MovieCastDto>
    {
        private readonly string[] CastRoles = { "Principal", "Secundario", "Cameo" };

        public ActualizarMovieCastDtoValidator()
        {
            // Para actualización, el ID es obligatorio
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El ID del registro de reparto es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("El ID de la película es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.ActorId)
                .GreaterThan(0).WithMessage("El ID del actor es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.CharacterName)
                .NotEmpty().WithMessage("El nombre del personaje es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre del personaje no puede exceder los 100 caracteres.");

            RuleFor(x => x.CastRole)
                .NotEmpty().WithMessage("El tipo de rol es obligatorio.")
                .Must(BeAValidCastRole).WithMessage("El tipo de rol debe ser Principal, Secundario o Cameo.");

            RuleFor(x => x.CreditOrder)
                .GreaterThan(0).WithMessage("El orden en los créditos debe ser mayor que cero.");
        }

        private bool BeAValidCastRole(string castRole) => CastRoles.Contains(castRole);
    }
}
