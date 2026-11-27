using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IMovieRepository : IBaseRepository<Movie>
    {
        Task<bool> ExistsTitleAsync(string title);
    }
}
