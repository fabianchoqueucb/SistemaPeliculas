using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PeliculasContext _context;
        public readonly IMovieRepository? _movieRepository;
        public readonly IReviewRepository? _reviewRepository;
        public readonly IBaseRepository<Actor>? _actorRepository;
        public readonly IWatchlistRepository? _watchlistRepository;
        public readonly IMovieCastRepository? _movieCastRepository;
        public readonly IAwardRepository? _awardRepository;
        public readonly ISoundtrackRepository? _soundtrackRepository;
        public readonly IFilmingLocationRepository? _filmingLocationRepository;
        public readonly IBaseRepository<User>? _userRepository;
        public readonly IBaseRepository<Comment>? _commentRepository;

        public UnitOfWork(PeliculasContext context)
        {
            _context = context;
        }

        public IMovieRepository MovieRepository =>
            _movieRepository ?? new MovieRepository(_context);

        public IReviewRepository ReviewRepository =>
            _reviewRepository ?? new ReviewRepository(_context);

        public IBaseRepository<Actor> ActorRepository =>
            _actorRepository ?? new BaseRepository<Actor>(_context);

        public IWatchlistRepository WatchlistRepository =>
            _watchlistRepository ?? new WatchlistRepository(_context);

        public IMovieCastRepository MovieCastRepository =>
            _movieCastRepository ?? new MovieCastRepository(_context);

        public IAwardRepository AwardRepository =>
            _awardRepository ?? new AwardRepository(_context);

        public ISoundtrackRepository SoundtrackRepository =>
            _soundtrackRepository ?? new SoundtrackRepository(_context);

        public IFilmingLocationRepository FilmingLocationRepository =>
            _filmingLocationRepository ?? new FilmingLocationRepository(_context);

        public IBaseRepository<User> UserRepository =>
            _userRepository ?? new BaseRepository<User>(_context);

        public IBaseRepository<Comment> CommentRepository =>
            _commentRepository ?? new BaseRepository<Comment>(_context);

        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
