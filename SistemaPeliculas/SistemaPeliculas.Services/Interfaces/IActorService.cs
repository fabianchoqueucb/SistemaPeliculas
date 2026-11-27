using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IActorService
    {
        Task<IEnumerable<Actor>> GetActorsAsync(ActorQueryFilters? filters);
        Task<Actor?> GetActorByIdAsync(int id);
        Task InsertActor(Actor actor);
        Task UpdateActor(Actor actor);
        Task DeleteActor(int id);
    }
}
