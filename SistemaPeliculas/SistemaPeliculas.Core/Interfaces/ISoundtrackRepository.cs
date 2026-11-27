using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface ISoundtrackRepository : IBaseRepository<Soundtrack>
    {
        Task<IEnumerable<Soundtrack>> GetAllWithMovieAsync();
        Task<Soundtrack?> GetByIdWithMovieAsync(int id);
        Task<IEnumerable<Soundtrack>> GetByMovieAsync(int movieId);
    }
}
