using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class FilmingLocationRepository : BaseRepository<FilmingLocation>, IFilmingLocationRepository
    {
        public FilmingLocationRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<IEnumerable<FilmingLocation>> GetAllWithMovieAsync()
        {
            return await _entities.Include(x => x.Movie).ToListAsync();
        }

        public async Task<FilmingLocation?> GetByIdWithMovieAsync(int id)
        {
            return await _entities.Include(x => x.Movie).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<FilmingLocation>> GetByMovieAsync(int movieId)
        {
            return await _entities.Where(x => x.MovieId == movieId).ToListAsync();
        }
    }
}
