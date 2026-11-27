using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class MovieCastRepository : BaseRepository<MovieCast>, IMovieCastRepository
    {
        public MovieCastRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MovieCast>> GetAllWithDetailsAsync()
        {
            return await _entities
                .Include(x => x.Movie)
                .Include(x => x.Actor)
                .ToListAsync();
        }

        public async Task<MovieCast?> GetByIdWithDetailsAsync(int id)
        {
            return await _entities
                .Include(x => x.Movie)
                .Include(x => x.Actor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<MovieCast>> GetByMovieAsync(int movieId)
        {
            return await _entities.Where(x => x.MovieId == movieId).ToListAsync();
        }
    }
}
