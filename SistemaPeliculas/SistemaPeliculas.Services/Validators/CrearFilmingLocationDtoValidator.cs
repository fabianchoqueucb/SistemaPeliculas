using FluentValidation;
using SistemaPeliculas.Core.DTOs;

namespace SistemaPeliculas.Services.Validators
{
    public class CrearFilmingLocationDtoValidator : AbstractValidator<FilmingLocationDto>
    {
        public CrearFilmingLocationDtoValidator()
        {
            // Para creación, el ID no debería enviarse o debería ser 0
            RuleFor(x => x.Id)
                .Equal(0).When(x => x.Id != 0)
                .WithMessage("El ID debe ser 0 o no enviarse para registrar una locación.");

            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("El ID de la película es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.PlaceName)
                .NotEmpty().WithMessage("El nombre del lugar es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre del lugar no puede exceder los 150 caracteres.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("La ciudad es obligatoria.")
                .MaximumLength(100).WithMessage("La ciudad no puede exceder los 100 caracteres.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("El país es obligatorio.")
                .MaximumLength(100).WithMessage("El país no puede exceder los 100 caracteres.");

            RuleFor(x => x.LocationType)
                .NotEmpty().WithMessage("El tipo de locación es obligatorio."); // Que sea Estudio o Exterior lo valida la regla de negocio 5 en el servicio

            // Validación para las fechas de rodaje
            RuleFor(x => x.ShootingStartDate)
                .NotEmpty().WithMessage("La fecha de inicio del rodaje es obligatoria.")
                .Must(BeAValidDate).WithMessage("La fecha de inicio del rodaje debe tener un formato válido (dd-MM-yyyy o similar).");

            RuleFor(x => x.ShootingEndDate)
                .NotEmpty().WithMessage("La fecha de fin del rodaje es obligatoria.")
                .Must(BeAValidDate).WithMessage("La fecha de fin del rodaje debe tener un formato válido (dd-MM-yyyy o similar).");

            RuleFor(x => x.SceneDescription)
                .NotEmpty().WithMessage("La descripción de la escena es obligatoria.")
                .MaximumLength(500).WithMessage("La descripción de la escena no puede exceder los 500 caracteres.");
        }

        private bool BeAValidDate(string date) => DateTime.TryParse(date, out _);
    }
}
