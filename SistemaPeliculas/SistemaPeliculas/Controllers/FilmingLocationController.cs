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
    public class FilmingLocationController : ControllerBase
    {
        private readonly IFilmingLocationService _filmingLocationService;
        private readonly IMapper _mapper;
        private readonly CrearFilmingLocationDtoValidator _crearValidator;
        private readonly ActualizarFilmingLocationDtoValidator _actualizarValidator;

        public FilmingLocationController(IMapper mapper, IFilmingLocationService filmingLocationService,
            CrearFilmingLocationDtoValidator crearValidator,
            ActualizarFilmingLocationDtoValidator actualizarValidator)
        {
            _filmingLocationService = filmingLocationService;
            _mapper = mapper;
            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetFilmingLocations([FromQuery] FilmingLocationQueryFilters? filters)
        {
            var filmingLocations = await _filmingLocationService.GetAllFilmingLocationsAsync(filters);
            var filmingLocationsDto = _mapper.Map<IEnumerable<FilmingLocationDto>>(filmingLocations);
            var response = new ApiResponse<IEnumerable<FilmingLocationDto>>(filmingLocationsDto);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFilmingLocationById(int id)
        {
            var filmingLocation = await _filmingLocationService.GetFilmingLocationByIdAsync(id);
            if (filmingLocation == null)
                return NotFound(new { message = "Locación no encontrada." });

            var filmingLocationDto = _mapper.Map<FilmingLocationDto>(filmingLocation);
            var response = new ApiResponse<FilmingLocationDto>(filmingLocationDto);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> InsertFilmingLocation(FilmingLocationDto filmingLocationDto)
        {
            // Validar el DTO
            var validationResult = await _crearValidator.ValidateAsync(filmingLocationDto);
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
                var filmingLocation = _mapper.Map<FilmingLocation>(filmingLocationDto);
                await _filmingLocationService.InsertFilmingLocation(filmingLocation);

                var created = await _filmingLocationService.GetFilmingLocationByIdAsync(filmingLocation.Id);
                var resultDto = _mapper.Map<FilmingLocationDto>(created);
                var response = new ApiResponse<FilmingLocationDto>(resultDto);
                return CreatedAtAction(nameof(GetFilmingLocationById), new { id = filmingLocation.Id }, response);
            }
            catch (BusinessException)
            {
                // Re-lanzamos para que el Middleware genere la respuesta estructurada
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al registrar la locación", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFilmingLocation(int id, [FromBody] FilmingLocationDto filmingLocationDto)
        {
            if (id != filmingLocationDto.Id)
                throw new BusinessException("El ID de la locación no coincide.");

            // Validar el DTO
            var validationResult = await _actualizarValidator.ValidateAsync(filmingLocationDto);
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
                var filmingLocation = _mapper.Map<FilmingLocation>(filmingLocationDto);
                await _filmingLocationService.UpdateFilmingLocation(filmingLocation);

                var updated = await _filmingLocationService.GetFilmingLocationByIdAsync(id);
                var resultDto = _mapper.Map<FilmingLocationDto>(updated);
                return Ok(new ApiResponse<FilmingLocationDto>(resultDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar la locación", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilmingLocation(int id)
        {
            // Validar que el ID sea válido
            if (id <= 0)
                throw new BusinessException("El ID debe ser mayor que cero.");

            try
            {
                await _filmingLocationService.DeleteFilmingLocation(id);
                return NoContent(); // 204 sin contenido
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar la locación", error = ex.Message });
            }
        }
    }
}
