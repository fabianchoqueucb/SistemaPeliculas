using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IActorRepository : IBaseRepository<Actor>
    {
        Task<IEnumerable<Actor>> GetActorsWithMovieAsync();
        Task<Actor?> GetActorWithDetailsAsync(int id);
    }
}
