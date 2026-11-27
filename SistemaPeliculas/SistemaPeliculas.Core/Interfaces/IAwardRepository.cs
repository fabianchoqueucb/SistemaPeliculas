using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IAwardRepository : IBaseRepository<Award>
    {
        Task<IEnumerable<Award>> GetAllWithDetailsAsync();
        Task<Award?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Award>> GetByAwardCategoryYearAsync(string awardName, string category, int year);
        Task<IEnumerable<Award>> GetByMovieAndActorAsync(int movieId, int actorId);
    }
}
