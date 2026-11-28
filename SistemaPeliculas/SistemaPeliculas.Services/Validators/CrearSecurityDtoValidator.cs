using FluentValidation;
using SistemaPeliculas.Core.DTOs;
using SistemaPeliculas.Core.Enums;

namespace SistemaPeliculas.Services.Validators
{
    public class CrearSecurityDtoValidator : AbstractValidator<SecurityDto>
    {
        private readonly string[] Roles = { nameof(RoleType.Administrator), nameof(RoleType.Consumer) };

        public CrearSecurityDtoValidator()
        {
            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("El login es obligatorio.")
                .MaximumLength(50).WithMessage("El login no puede exceder los 50 caracteres.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("El rol es obligatorio.")
                .Must(BeAValidRole).WithMessage("El rol debe ser Administrator o Consumer.");
        }

        private bool BeAValidRole(string role) => Roles.Contains(role);
    }
}
