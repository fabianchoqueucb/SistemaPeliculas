using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllReviewsAsync(ReviewQueryFilters? filters);
        Task<Review?> GetReviewByIdAsync(int id);
        Task<IEnumerable<Review>> GetReviewsByMovieAsync(int movieId);
        Task InsertReview(Review review);
        Task UpdateReview(Review review);
        Task DeleteReview(int id);
    }
}
