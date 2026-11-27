using System.Net;
using SistemaPeliculas.Core.CustomEntities;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Helpers;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class AwardService : IAwardService
    {
        public readonly IUnitOfWork _unitOfWork;

        public AwardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Award>> GetAllAwardsAsync(AwardQueryFilters? filters)
        {
            var awards = await _unitOfWork.AwardRepository.GetAllWithDetailsAsync();

            if (filters.MovieId != null)
            {
                awards = awards.Where(x => x.MovieId == filters.MovieId);
            }
            if (filters.ActorId != null)
            {
                awards = awards.Where(x => x.ActorId == filters.ActorId);
            }
            if (filters.Year != null)
            {
                awards = awards.Where(x => x.Year == filters.Year);
            }
            if (!string.IsNullOrWhiteSpace(filters.Result))
            {
                awards = awards.Where(x => x.Result.ToLower() == filters.Result.ToLower());
            }

            return awards;
        }

        public async Task<IEnumerable<AwardDetalle>> GetAllAwardsDapperAsync(int limit = 10)
        {
            return await _unitOfWork.AwardRepository.GetAllAwardsDapperAsync(limit);
        }

        public async Task<Award?> GetAwardByIdAsync(int id)
        {
            return await _unitOfWork.AwardRepository.GetByIdWithDetailsAsync(id);
        }

        public async Task InsertAward(Award award)
        {
            await ValidarReglasPremio(award);

            await _unitOfWork.AwardRepository.Add(award);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAward(Award award)
        {
            //0. El premio debe existir
            var existing = await _unitOfWork.AwardRepository.GetById(award.Id);
            if (existing == null)
                throw new BusinessException("El premio no existe", HttpStatusCode.NotFound);

            await ValidarReglasPremio(award);

            existing.AwardName = award.AwardName;
            existing.Category = award.Category;
            existing.Year = award.Year;
            existing.MovieId = award.MovieId;
            existing.ActorId = award.ActorId;
            existing.Result = award.Result;

            await _unitOfWork.AwardRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAward(int id)
        {
            //0. El premio debe existir
            var award = await _unitOfWork.AwardRepository.GetById(id);
            if (award == null)
                throw new BusinessException("El premio no existe", HttpStatusCode.NotFound);

            await _unitOfWork.AwardRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task ValidarReglasPremio(Award award)
        {
            //1. La película debe existir. Si viene ActorId, el actor también
            var movie = await _unitOfWork.MovieRepository.GetById(award.MovieId);
            if (movie == null)
                throw new BusinessException("La película no existe");

            if (award.ActorId != null)
            {
                var actor = await _unitOfWork.ActorRepository.GetById(award.ActorId.Value);
                if (actor == null)
                    throw new BusinessException("El actor no existe");
            }

            //2. El año no puede ser anterior al estreno de la película ni mayor al año actual
            if (award.Year < movie.ReleaseDate.Year)
                throw new BusinessException($"El año del premio no puede ser anterior al estreno de la película ({movie.ReleaseDate.Year})");

            if (award.Year > DateTime.Now.Year)
                throw new BusinessException($"El año del premio no puede ser mayor al año actual ({DateTime.Now.Year})");

            //3. Si la categoría es de actuación, ActorId es obligatorio
            //   y el actor tiene que estar en el reparto de esa película
            if (Procesos.EsCategoriaActuacion(award.Category))
            {
                if (award.ActorId == null)
                    throw new BusinessException("En una categoría de actuación el actor es obligatorio");

                var reparto = await _unitOfWork.MovieCastRepository.GetByMovieAsync(award.MovieId);
                if (!reparto.Any(x => x.ActorId == award.ActorId))
                    throw new BusinessException("El actor no forma parte del reparto de esta película");
            }

            // Premios con el mismo nombre, categoría y año (sin contar el que se está editando)
            var mismaEdicion = (await _unitOfWork.AwardRepository
                    .GetByAwardCategoryYearAsync(award.AwardName, award.Category, award.Year))
                .Where(x => x.Id != award.Id);

            //4. Solo puede haber un "Ganador" por AwardName + Category + Year
            if (award.Result == "Ganador" && mismaEdicion.Any(x => x.Result == "Ganador"))
                throw new BusinessException($"Ya existe un ganador de '{award.AwardName} - {award.Category}' en {award.Year}");

            //5. No se puede registrar dos veces la misma nominación
            //   (mismo AwardName + Category + Year + MovieId + ActorId)
            if (mismaEdicion.Any(x => x.MovieId == award.MovieId && x.ActorId == award.ActorId))
                throw new BusinessException("Esta nominación ya está registrada");
        }
    }
}
