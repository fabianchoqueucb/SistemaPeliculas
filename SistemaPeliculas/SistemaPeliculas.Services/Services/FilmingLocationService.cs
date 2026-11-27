using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class FilmingLocationService : IFilmingLocationService
    {
        public readonly IUnitOfWork _unitOfWork;

        private readonly string[] LocationTypes = { "Estudio", "Exterior" };

        public FilmingLocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FilmingLocation>> GetAllFilmingLocationsAsync(FilmingLocationQueryFilters? filters)
        {
            var locations = await _unitOfWork.FilmingLocationRepository.GetAllWithMovieAsync();

            if (filters.MovieId != null)
            {
                locations = locations.Where(x => x.MovieId == filters.MovieId);
            }
            if (!string.IsNullOrWhiteSpace(filters.Country))
            {
                locations = locations.Where(x => x.Country.ToLower()
                    .Contains(filters.Country.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(filters.LocationType))
            {
                locations = locations.Where(x => x.LocationType.ToLower() == filters.LocationType.ToLower());
            }

            return locations;
        }

        public async Task<FilmingLocation?> GetFilmingLocationByIdAsync(int id)
        {
            return await _unitOfWork.FilmingLocationRepository.GetByIdWithMovieAsync(id);
        }

        public async Task InsertFilmingLocation(FilmingLocation filmingLocation)
        {
            await ValidarReglasLocacion(filmingLocation);

            await _unitOfWork.FilmingLocationRepository.Add(filmingLocation);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateFilmingLocation(FilmingLocation filmingLocation)
        {
            //0. La locación debe existir
            var existing = await _unitOfWork.FilmingLocationRepository.GetById(filmingLocation.Id);
            if (existing == null)
                throw new BusinessException("La locación no existe", HttpStatusCode.NotFound);

            await ValidarReglasLocacion(filmingLocation);

            existing.MovieId = filmingLocation.MovieId;
            existing.PlaceName = filmingLocation.PlaceName;
            existing.City = filmingLocation.City;
            existing.Country = filmingLocation.Country;
            existing.LocationType = filmingLocation.LocationType;
            existing.ShootingStartDate = filmingLocation.ShootingStartDate;
            existing.ShootingEndDate = filmingLocation.ShootingEndDate;
            existing.SceneDescription = filmingLocation.SceneDescription;

            await _unitOfWork.FilmingLocationRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteFilmingLocation(int id)
        {
            //0. La locación debe existir
            var filmingLocation = await _unitOfWork.FilmingLocationRepository.GetById(id);
            if (filmingLocation == null)
                throw new BusinessException("La locación no existe", HttpStatusCode.NotFound);

            await _unitOfWork.FilmingLocationRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task ValidarReglasLocacion(FilmingLocation filmingLocation)
        {
            //1. La película debe existir
            var movie = await _unitOfWork.MovieRepository.GetById(filmingLocation.MovieId);
            if (movie == null)
                throw new BusinessException("La película no existe");

            //2. La fecha de fin del rodaje no puede ser anterior a la de inicio
            if (filmingLocation.ShootingEndDate < filmingLocation.ShootingStartDate)
                throw new BusinessException("La fecha de fin del rodaje no puede ser anterior a la fecha de inicio");

            //3. El rodaje tiene que terminar antes de la fecha de estreno de la película
            if (filmingLocation.ShootingEndDate >= movie.ReleaseDate)
                throw new BusinessException($"El rodaje debe terminar antes del estreno de la película ({movie.ReleaseDate:dd-MM-yyyy})");

            //4. El mismo lugar (PlaceName + City) no puede repetirse en la misma película
            var locacionesPelicula = (await _unitOfWork.FilmingLocationRepository.GetByMovieAsync(filmingLocation.MovieId))
                .Where(x => x.Id != filmingLocation.Id);
            if (locacionesPelicula.Any(x => x.PlaceName.ToLower() == filmingLocation.PlaceName.ToLower()
                                         && x.City.ToLower() == filmingLocation.City.ToLower()))
                throw new BusinessException("Esta locación ya está registrada para la película");

            //5. LocationType solo puede ser "Estudio" o "Exterior"
            if (!LocationTypes.Contains(filmingLocation.LocationType))
                throw new BusinessException("El tipo de locación solo puede ser Estudio o Exterior");
        }
    }
}
