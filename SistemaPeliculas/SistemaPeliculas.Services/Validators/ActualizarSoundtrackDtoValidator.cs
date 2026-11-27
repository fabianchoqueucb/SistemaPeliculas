using FluentValidation;
using SistemaPeliculas.Core.DTOs;

namespace SistemaPeliculas.Services.Validators
{
    public class ActualizarSoundtrackDtoValidator : AbstractValidator<SoundtrackDto>
    {
        private readonly string[] TrackTypes = { "Original", "Licenciada" };

        public ActualizarSoundtrackDtoValidator()
        {
            // Para actualización, el ID es obligatorio
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("El ID de la canción es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("El ID de la película es obligatorio y debe ser mayor que cero.");

            RuleFor(x => x.SongTitle)
                .NotEmpty().WithMessage("El título de la canción es obligatorio.")
                .MaximumLength(150).WithMessage("El título de la canción no puede exceder los 150 caracteres.");

            RuleFor(x => x.Artist)
                .NotEmpty().WithMessage("El artista es obligatorio.")
                .MaximumLength(100).WithMessage("El artista no puede exceder los 100 caracteres.");

            RuleFor(x => x.Composer)
                .NotEmpty().WithMessage("El compositor es obligatorio.")
                .MaximumLength(100).WithMessage("El compositor no puede exceder los 100 caracteres.");

            RuleFor(x => x.Duration)
                .NotEmpty().WithMessage("La duración es obligatoria.")
                .MaximumLength(10).WithMessage("La duración no puede exceder los 10 caracteres.");

            RuleFor(x => x.AppearanceMinute)
                .GreaterThanOrEqualTo(0).WithMessage("El minuto de aparición no puede ser negativo.");

            RuleFor(x => x.TrackType)
                .NotEmpty().WithMessage("El tipo de pista es obligatorio.")
                .Must(BeAValidTrackType).WithMessage("El tipo de pista debe ser Original o Licenciada.");
        }

        private bool BeAValidTrackType(string trackType) => TrackTypes.Contains(trackType);
    }
}
