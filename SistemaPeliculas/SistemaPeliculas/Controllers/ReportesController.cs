using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPeliculas.Api.Response;
using SistemaPeliculas.Core.DTOs.Reporteria;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly IReportesService _reportesService;
        private readonly IMapper _mapper;
        public ReportesController(IReportesService reportesService,
            IMapper mapper)
        {
            _reportesService = reportesService;
            _mapper = mapper;
        }

        [HttpGet("actores-mas-premiados")]
        public async Task<IActionResult> GetActoresMasPremiados([FromQuery] int limit = 10)
        {
            var actores = await _reportesService.GetActoresMasPremiadosAsync(limit);

            var actoresResult = _mapper.Map<IEnumerable<ActorMasPremiadoDto>>(actores);

            var response = new ApiResponse<IEnumerable<ActorMasPremiadoDto>>(actoresResult);

            return Ok(response);
        }

        [HttpGet("peliculas-mas-canciones")]
        public async Task<IActionResult> GetPeliculasMasCanciones([FromQuery] int limit = 10)
        {
            var peliculas = await _reportesService.GetPeliculasMasCancionesAsync(limit);

            var peliculasResult = _mapper.Map<IEnumerable<PeliculaMasCancionesDto>>(peliculas);

            var response = new ApiResponse<IEnumerable<PeliculaMasCancionesDto>>(peliculasResult);

            return Ok(response);
        }

        [HttpGet("paises-locaciones")]
        public async Task<IActionResult> GetPaisesLocaciones([FromQuery] int limit = 10)
        {
            var paises = await _reportesService.GetPaisesLocacionesAsync(limit);

            var paisesResult = _mapper.Map<IEnumerable<PaisLocacionesDto>>(paises);

            var response = new ApiResponse<IEnumerable<PaisLocacionesDto>>(paisesResult);

            return Ok(response);
        }
    }
}
