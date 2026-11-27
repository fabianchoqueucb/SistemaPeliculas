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
    public class MovieCastController : ControllerBase
    {
        private readonly IMovieCastService _movieCastService;
        private readonly IMapper _mapper;
        private readonly CrearMovieCastDtoValidator _crearValidator;
        private readonly ActualizarMovieCastDtoValidator _actualizarValidator;

        public MovieCastController(IMapper mapper, IMovieCastService movieCastService,
            CrearMovieCastDtoValidator crearValidator,
            ActualizarMovieCastDtoValidator actualizarValidator)
        {
            _movieCastService = movieCastService;
            _mapper = mapper;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetMovieCast([FromQuery] MovieCastQueryFilters? filters)
        {
            var movieCast = await _movieCastService.GetAllMovieCastAsync(filters);
            var movieCastDto = _mapper.Map<IEnumerable<MovieCastDto>>(movieCast);
            var response = new ApiResponse<IEnumerable<MovieCastDto>>(movieCastDto);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieCastById(int id)
        {
            var movieCast = await _movieCastService.GetMovieCastByIdAsync(id);
            if (movieCast == null)
                return NotFound(new { message = "Registro de reparto no encontrado." });

            var movieCastDto = _mapper.Map<MovieCastDto>(movieCast);
            var response = new ApiResponse<MovieCastDto>(movieCastDto);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> InsertMovieCast(MovieCastDto movieCastDto)
        {
            // Validar el DTO
            var validationResult = await _crearValidator.ValidateAsync(movieCastDto);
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
                var movieCast = _mapper.Map<MovieCast>(movieCastDto);
                await _movieCastService.InsertMovieCast(movieCast);

                var created = await _movieCastService.GetMovieCastByIdAsync(movieCast.Id);
                var resultDto = _mapper.Map<MovieCastDto>(created);
                var response = new ApiResponse<MovieCastDto>(resultDto);
                return CreatedAtAction(nameof(GetMovieCastById), new { id = movieCast.Id }, response);
            }
            catch (BusinessException)
            {
                // Re-lanzamos para que el Middleware genere la respuesta estructurada
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al registrar el reparto", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovieCast(int id, [FromBody] MovieCastDto movieCastDto)
        {
            if (id != movieCastDto.Id)
                throw new BusinessException("El ID del registro de reparto no coincide.");

            // Validar el DTO
            var validationResult = await _actualizarValidator.ValidateAsync(movieCastDto);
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
                var movieCast = _mapper.Map<MovieCast>(movieCastDto);
                await _movieCastService.UpdateMovieCast(movieCast);

                var updated = await _movieCastService.GetMovieCastByIdAsync(id);
                var resultDto = _mapper.Map<MovieCastDto>(updated);
                return Ok(new ApiResponse<MovieCastDto>(resultDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el reparto", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovieCast(int id)
        {
            // Validar que el ID sea válido
            if (id <= 0)
                throw new BusinessException("El ID debe ser mayor que cero.");

            try
            {
                await _movieCastService.DeleteMovieCast(id);
                return NoContent(); // 204 sin contenido
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar del reparto", error = ex.Message });
            }
        }
    }
}
