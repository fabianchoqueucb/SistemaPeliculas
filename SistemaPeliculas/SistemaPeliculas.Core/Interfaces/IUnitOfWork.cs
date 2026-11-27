using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IMovieRepository MovieRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IActorRepository ActorRepository { get; }
        IWatchlistRepository WatchlistRepository { get; }
        IMovieCastRepository MovieCastRepository { get; }
        IAwardRepository AwardRepository { get; }
        ISoundtrackRepository SoundtrackRepository { get; }
        IBaseRepository<User> UserRepository { get; }
        IBaseRepository<Comment> CommentRepository { get; }

        void SaveChanges();
        Task SaveChangesAsync();
    }
}
