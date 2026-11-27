using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPeliculas.Api.Response;
using SistemaPeliculas.Core.DTOs;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;
using SistemaPeliculas.Services.Validators;

namespace SistemaPeliculas.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AwardController : ControllerBase
    {
        private readonly IAwardService _awardService;
        private readonly IMapper _mapper;
        private readonly CrearAwardDtoValidator _crearValidator;
        private readonly ActualizarAwardDtoValidator _actualizarValidator;

        public AwardController(IMapper mapper, IAwardService awardService,
            CrearAwardDtoValidator crearValidator,
            ActualizarAwardDtoValidator actualizarValidator)
        {
            _awardService = awardService;
            _mapper = mapper;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAwards([FromQuery] AwardQueryFilters? filters)
        {
            var awards = await _awardService.GetAllAwardsAsync(filters);
            var awardsDto = _mapper.Map<IEnumerable<AwardDto>>(awards);
            var response = new ApiResponse<IEnumerable<AwardDto>>(awardsDto);
            return Ok(response);
        }

        [HttpGet("dapper")]
        public async Task<IActionResult> GetAwardsDapper([FromQuery] int limit = 10)
        {
            var awards = await _awardService.GetAllAwardsDapperAsync(limit);
            var awardsDto = _mapper.Map<IEnumerable<AwardDto>>(awards);
            var response = new ApiResponse<IEnumerable<AwardDto>>(awardsDto);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAwardById(int id)
        {
            var award = await _awardService.GetAwardByIdAsync(id);
            if (award == null)
                return NotFound(new { message = "Premio no encontrado." });

            var awardDto = _mapper.Map<AwardDto>(award);
            var response = new ApiResponse<AwardDto>(awardDto);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> InsertAward(AwardDto awardDto)
        {
            // Validar el DTO
            var validationResult = await _crearValidator.ValidateAsync(awardDto);
            if (!validationResult.IsValid)
            {
                throw new BusinessException(message: "Error de validación", details: validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                }));
            }

            try
            {
                var award = _mapper.Map<Award>(awardDto);
                await _awardService.InsertAward(award);

                var created = await _awardService.GetAwardByIdAsync(award.Id);
                var resultDto = _mapper.Map<AwardDto>(created);
                var response = new ApiResponse<AwardDto>(resultDto);
                return CreatedAtAction(nameof(GetAwardById), new { id = award.Id }, response);
            }
            catch (BusinessException)
            {
                // Re-lanzamos para que el Middleware genere la respuesta estructurada
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al registrar el premio", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAward(int id, [FromBody] AwardDto awardDto)
        {
            if (id != awardDto.Id)
                throw new BusinessException("El ID del premio no coincide.");

            // Validar el DTO
            var validationResult = await _actualizarValidator.ValidateAsync(awardDto);
            if (!validationResult.IsValid)
            {
                throw new BusinessException(message: "Error de validación", details: validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                }));
            }

            try
            {
                var award = _mapper.Map<Award>(awardDto);
                await _awardService.UpdateAward(award);

                var updated = await _awardService.GetAwardByIdAsync(id);
                var resultDto = _mapper.Map<AwardDto>(updated);
                return Ok(new ApiResponse<AwardDto>(resultDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el premio", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAward(int id)
        {
            // Validar que el ID sea válido
            if (id <= 0)
                throw new BusinessException("El ID debe ser mayor que cero.");

            try
            {
                await _awardService.DeleteAward(id);
                return NoContent(); // 204 sin contenido
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el premio", error = ex.Message });
            }
        }
    }
}
