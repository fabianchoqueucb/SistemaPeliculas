using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IMovieCastRepository : IBaseRepository<MovieCast>
    {
        Task<IEnumerable<MovieCast>> GetAllWithDetailsAsync();
        Task<MovieCast?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<MovieCast>> GetByMovieAsync(int movieId);
    }
}
