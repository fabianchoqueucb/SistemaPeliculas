using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class MovieRepository : BaseRepository<Movie>, IMovieRepository
    {
        public MovieRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<bool> ExistsTitleAsync(string title)
        {
            return await _entities.AnyAsync(m => m.Title.ToLower() == title.ToLower());
        }
    }
}
