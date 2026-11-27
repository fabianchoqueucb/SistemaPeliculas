using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class ReviewRepository : BaseRepository<Review>, IReviewRepository
    {
        public ReviewRepository(PeliculasContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _entities.Include(r => r.User).ToListAsync();
        }

        public async Task<Review?> GetReviewByIdAsync(int id)
        {
            return await _entities.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Review>> GetReviewsByMovieAsync(int movieId)
        {
            return await _entities
                .Include(r => r.User)
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task<bool> ExistsReviewAsync(int userId, int movieId)
        {
            return await _entities.AnyAsync(r => r.UserId == userId && r.MovieId == movieId);
        }
    }
}
