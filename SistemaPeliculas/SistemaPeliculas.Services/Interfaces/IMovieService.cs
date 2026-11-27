using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync(MovieQueryFilters? filters);
        Task<Movie?> GetMovieByIdAsync(int id);
        Task InsertMovie(Movie movie);
        Task UpdateMovie(Movie movie);
        Task DeleteMovie(int id);
    }
}
