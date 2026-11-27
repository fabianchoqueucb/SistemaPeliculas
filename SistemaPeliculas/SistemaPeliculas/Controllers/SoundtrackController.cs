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
    public class SoundtrackController : ControllerBase
    {
        private readonly ISoundtrackService _soundtrackService;
        private readonly IMapper _mapper;
        private readonly CrearSoundtrackDtoValidator _crearValidator;
        private readonly ActualizarSoundtrackDtoValidator _actualizarValidator;

        public SoundtrackController(IMapper mapper, ISoundtrackService soundtrackService,
            CrearSoundtrackDtoValidator crearValidator,
            ActualizarSoundtrackDtoValidator actualizarValidator)
        {
            _soundtrackService = soundtrackService;
            _mapper = mapper;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetSoundtracks([FromQuery] SoundtrackQueryFilters? filters)
        {
            var soundtracks = await _soundtrackService.GetAllSoundtracksAsync(filters);
            var soundtracksDto = _mapper.Map<IEnumerable<SoundtrackDto>>(soundtracks);
            var response = new ApiResponse<IEnumerable<SoundtrackDto>>(soundtracksDto);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSoundtrackById(int id)
        {
            var soundtrack = await _soundtrackService.GetSoundtrackByIdAsync(id);
            if (soundtrack == null)
                return NotFound(new { message = "Canción no encontrada." });

            var soundtrackDto = _mapper.Map<SoundtrackDto>(soundtrack);
            var response = new ApiResponse<SoundtrackDto>(soundtrackDto);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> InsertSoundtrack(SoundtrackDto soundtrackDto)
        {
            // Validar el DTO
            var validationResult = await _crearValidator.ValidateAsync(soundtrackDto);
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
                var soundtrack = _mapper.Map<Soundtrack>(soundtrackDto);
                await _soundtrackService.InsertSoundtrack(soundtrack);

                var created = await _soundtrackService.GetSoundtrackByIdAsync(soundtrack.Id);
                var resultDto = _mapper.Map<SoundtrackDto>(created);
                var response = new ApiResponse<SoundtrackDto>(resultDto);
                return CreatedAtAction(nameof(GetSoundtrackById), new { id = soundtrack.Id }, response);
            }
            catch (BusinessException)
            {
                // Re-lanzamos para que el Middleware genere la respuesta estructurada
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al registrar la canción", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSoundtrack(int id, [FromBody] SoundtrackDto soundtrackDto)
        {
            if (id != soundtrackDto.Id)
                throw new BusinessException("El ID de la canción no coincide.");

            // Validar el DTO
            var validationResult = await _actualizarValidator.ValidateAsync(soundtrackDto);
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
                var soundtrack = _mapper.Map<Soundtrack>(soundtrackDto);
                await _soundtrackService.UpdateSoundtrack(soundtrack);

                var updated = await _soundtrackService.GetSoundtrackByIdAsync(id);
                var resultDto = _mapper.Map<SoundtrackDto>(updated);
                return Ok(new ApiResponse<SoundtrackDto>(resultDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar la canción", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSoundtrack(int id)
        {
            // Validar que el ID sea válido
            if (id <= 0)
                throw new BusinessException("El ID debe ser mayor que cero.");

            try
            {
                await _soundtrackService.DeleteSoundtrack(id);
                return NoContent(); // 204 sin contenido
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar la canción", error = ex.Message });
            }
        }
    }
}
