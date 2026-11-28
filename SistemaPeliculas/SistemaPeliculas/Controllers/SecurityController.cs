using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPeliculas.Api.Response;
using SistemaPeliculas.Core.DTOs;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Enums;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Services.Interfaces;
using SistemaPeliculas.Services.Validators;

namespace SistemaPeliculas.Api.Controllers
{
    // Solo el rol Administrator puede registrar usuarios (no así el rol Consumer)
    [Authorize(Roles = nameof(RoleType.Administrator))]
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        private readonly ISecurityService _securityService;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;
        private readonly CrearSecurityDtoValidator _crearValidator;

        public SecurityController(ISecurityService securityService,
            IMapper mapper,
            IPasswordService passwordService,
            CrearSecurityDtoValidator crearValidator)
        {
            _securityService = securityService;
            _mapper = mapper;
            _passwordService = passwordService;
            _crearValidator = crearValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SecurityDto securityDto)
        {
            // Validar el DTO
            var validationResult = await _crearValidator.ValidateAsync(securityDto);
            if (!validationResult.IsValid)
            {
                throw new BusinessException(message: "Error de validación", details: validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                }));
            }

            var security = _mapper.Map<Security>(securityDto);
            security.Password = _passwordService.Hash(security.Password);
            await _securityService.RegisterUser(security);

            // La respuesta no incluye la contraseña ni el hash
            var resultDto = _mapper.Map<SecurityResponseDto>(security);
            var response = new ApiResponse<SecurityResponseDto>(resultDto);
            return Ok(response);
        }
    }
}
