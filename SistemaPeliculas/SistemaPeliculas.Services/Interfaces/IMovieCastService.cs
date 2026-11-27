using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IMovieCastService
    {
        Task<IEnumerable<MovieCast>> GetAllMovieCastAsync(MovieCastQueryFilters? filters);
        Task<MovieCast?> GetMovieCastByIdAsync(int id);
        Task InsertMovieCast(MovieCast movieCast);
        Task UpdateMovieCast(MovieCast movieCast);
        Task DeleteMovieCast(int id);
    }
}
