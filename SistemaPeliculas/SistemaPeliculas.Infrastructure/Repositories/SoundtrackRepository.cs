using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class SoundtrackRepository : BaseRepository<Soundtrack>, ISoundtrackRepository
    {
        public SoundtrackRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Soundtrack>> GetAllWithMovieAsync()
        {
            return await _entities.Include(x => x.Movie).ToListAsync();
        }

        public async Task<Soundtrack?> GetByIdWithMovieAsync(int id)
        {
            return await _entities.Include(x => x.Movie).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Soundtrack>> GetByMovieAsync(int movieId)
        {
            return await _entities.Where(x => x.MovieId == movieId).ToListAsync();
        }
    }
}
