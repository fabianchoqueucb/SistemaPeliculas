using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IFilmingLocationRepository : IBaseRepository<FilmingLocation>
    {
        Task<IEnumerable<FilmingLocation>> GetAllWithMovieAsync();
        Task<FilmingLocation?> GetByIdWithMovieAsync(int id);
        Task<IEnumerable<FilmingLocation>> GetByMovieAsync(int movieId);
    }
}
