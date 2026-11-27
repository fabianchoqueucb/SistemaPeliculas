using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Helpers;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class MovieCastService : IMovieCastService
    {
        public readonly IUnitOfWork _unitOfWork;

        // Máximo de actores con rol "Principal" en una misma película
        private const int MaxPrincipales = 5;

        public MovieCastService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MovieCast>> GetAllMovieCastAsync(MovieCastQueryFilters? filters)
        {
            var movieCast = await _unitOfWork.MovieCastRepository.GetAllWithDetailsAsync();

            if (filters.MovieId != null)
            {
                // El reparto de una película se devuelve en el orden de los créditos
                movieCast = movieCast.Where(x => x.MovieId == filters.MovieId)
                    .OrderBy(x => x.CreditOrder);
            }
            if (filters.ActorId != null)
            {
                movieCast = movieCast.Where(x => x.ActorId == filters.ActorId);
            }
            if (!string.IsNullOrWhiteSpace(filters.CastRole))
            {
                movieCast = movieCast.Where(x => x.CastRole.ToLower() == filters.CastRole.ToLower());
            }

            return movieCast;
        }

        public async Task<MovieCast?> GetMovieCastByIdAsync(int id)
        {
            return await _unitOfWork.MovieCastRepository.GetByIdWithDetailsAsync(id);
        }

        public async Task InsertMovieCast(MovieCast movieCast)
        {
            await ValidarReglasReparto(movieCast, validarActorActivo: true);

            await _unitOfWork.MovieCastRepository.Add(movieCast);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateMovieCast(MovieCast movieCast)
        {
            //0. El registro de reparto debe existir
            var existing = await _unitOfWork.MovieCastRepository.GetById(movieCast.Id);
            if (existing == null)
                throw new BusinessException("El registro de reparto no existe", HttpStatusCode.NotFound);

            //6. Si el actor tiene un premio de actuación por esa película (Nominado o Ganador),
            //   no se puede cambiar el actor ni la película del registro
            if (existing.ActorId != movieCast.ActorId || existing.MovieId != movieCast.MovieId)
                await ValidarSinPremioActuacion(existing);

            // La regla 2 (actor activo) solo se revisa si se cambia el actor,
            // para poder corregir el personaje de un actor que ya se retiró
            await ValidarReglasReparto(movieCast, validarActorActivo: existing.ActorId != movieCast.ActorId);

            existing.MovieId = movieCast.MovieId;
            existing.ActorId = movieCast.ActorId;
            existing.CharacterName = movieCast.CharacterName;
            existing.CastRole = movieCast.CastRole;
            existing.CreditOrder = movieCast.CreditOrder;

            await _unitOfWork.MovieCastRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteMovieCast(int id)
        {
            //0. El registro de reparto debe existir
            var movieCast = await _unitOfWork.MovieCastRepository.GetById(id);
            if (movieCast == null)
                throw new BusinessException("El registro de reparto no existe", HttpStatusCode.NotFound);

            //6. No se puede eliminar del reparto a un actor que tenga un premio de actuación
            //   por esa película (cuenta tanto Nominado como Ganador)
            await ValidarSinPremioActuacion(movieCast);

            await _unitOfWork.MovieCastRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        //6. No se puede eliminar ni cambiar el actor o la película de un registro de reparto
        //   cuyo actor tiene un premio de actuación (Nominado o Ganador) por esa película
        private async Task ValidarSinPremioActuacion(MovieCast movieCast)
        {
            var premiosActor = await _unitOfWork.AwardRepository
                .GetByMovieAndActorAsync(movieCast.MovieId, movieCast.ActorId);
            if (premiosActor.Any(x => Procesos.EsCategoriaActuacion(x.Category)))
                throw new BusinessException("No se puede eliminar ni cambiar el actor o la película de un registro de reparto cuyo actor tiene un premio de actuación por esta película");
        }

        private async Task ValidarReglasReparto(MovieCast movieCast, bool validarActorActivo)
        {
            //1. La película y el actor deben existir
            var movie = await _unitOfWork.MovieRepository.GetById(movieCast.MovieId);
            if (movie == null)
                throw new BusinessException("La película no existe");

            var actor = await _unitOfWork.ActorRepository.GetById(movieCast.ActorId);
            if (actor == null)
                throw new BusinessException("El actor no existe");

            //2. El actor debe estar activo
            if (validarActorActivo && !actor.IsActive)
                throw new BusinessException("El actor no está activo y no puede agregarse al reparto");

            // Reparto actual de la película (sin contar el registro que se está editando)
            var repartoPelicula = (await _unitOfWork.MovieCastRepository.GetByMovieAsync(movieCast.MovieId))
                .Where(x => x.Id != movieCast.Id);

            //3. El mismo actor no puede estar dos veces en la misma película
            if (repartoPelicula.Any(x => x.ActorId == movieCast.ActorId))
                throw new BusinessException("El actor ya forma parte del reparto de esta película");

            //4. Máximo 5 actores con rol "Principal" por película
            if (movieCast.CastRole == "Principal" &&
                repartoPelicula.Count(x => x.CastRole == "Principal") >= MaxPrincipales)
                throw new BusinessException($"La película ya tiene {MaxPrincipales} actores con rol Principal");

            //5. CreditOrder es mayor a 0 y no se repite dentro de la misma película
            if (movieCast.CreditOrder <= 0)
                throw new BusinessException("El orden en los créditos debe ser mayor que cero");

            if (repartoPelicula.Any(x => x.CreditOrder == movieCast.CreditOrder))
                throw new BusinessException($"El orden {movieCast.CreditOrder} en los créditos ya está ocupado en esta película");
        }
    }
}
