using System.Data;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IMovieRepository MovieRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IBaseRepository<Actor> ActorRepository { get; }
        IWatchlistRepository WatchlistRepository { get; }
        IMovieCastRepository MovieCastRepository { get; }
        IAwardRepository AwardRepository { get; }
        ISoundtrackRepository SoundtrackRepository { get; }
        IFilmingLocationRepository FilmingLocationRepository { get; }
        IBaseRepository<User> UserRepository { get; }
        IBaseRepository<Comment> CommentRepository { get; }
        IReportesRepository ReportesRepository { get; }
        ISecurityRepository SecurityRepository { get; }

        void SaveChanges();
        Task SaveChangesAsync();

        //Dapper
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        IDbConnection? GetDbConnection();
        IDbTransaction? GetDbTransaction();
    }
}
