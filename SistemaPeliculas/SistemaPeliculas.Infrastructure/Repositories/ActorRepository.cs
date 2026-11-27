using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class ActorRepository : BaseRepository<Actor>, IActorRepository
    {
        public ActorRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Actor>> GetActorsWithMovieAsync()
        {
            return await _entities.Include(a => a.Movie).ToListAsync();
        }

        public async Task<Actor?> GetActorWithDetailsAsync(int id)
        {
            return await _entities
                .Include(a => a.Movie)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
