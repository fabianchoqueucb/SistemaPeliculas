using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
        public readonly IReportesRepository? _reportesRepository;
        public readonly ISecurityRepository? _securityRepository;

        //Dapper
        private readonly IDapperContext _dapper;
        private IDbContextTransaction? _efTransaction;

        public UnitOfWork(PeliculasContext context, IDapperContext dapper)
        {
            _context = context;
            _dapper = dapper;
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
            _awardRepository ?? new AwardRepository(_context, _dapper);

        public ISoundtrackRepository SoundtrackRepository =>
            _soundtrackRepository ?? new SoundtrackRepository(_context);

        public IFilmingLocationRepository FilmingLocationRepository =>
            _filmingLocationRepository ?? new FilmingLocationRepository(_context);

        public IBaseRepository<User> UserRepository =>
            _userRepository ?? new BaseRepository<User>(_context);

        public IBaseRepository<Comment> CommentRepository =>
            _commentRepository ?? new BaseRepository<Comment>(_context);

        public IReportesRepository ReportesRepository =>
            _reportesRepository ?? new ReportesRepository(_dapper);

        public ISecurityRepository SecurityRepository =>
            _securityRepository ?? new SecurityRepository(_context);

        public void Dispose()
        {
            if (_context != null)
            {
                _efTransaction?.Dispose();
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

        #region Dapper
        public async Task BeginTransactionAsync()
        {
            if (_efTransaction == null)
            {
                _efTransaction = await _context.Database.BeginTransactionAsync();

                // registrar la conexión/tx en DapperContext
                var conn = _context.Database.GetDbConnection();
                var tx = _efTransaction.GetDbTransaction();
                _dapper.SetAmbientConnection(conn, tx);
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_efTransaction != null)
                {
                    await _efTransaction.CommitAsync();
                    _efTransaction.Dispose();
                    _efTransaction = null;
                }
            }
            finally
            {
                _dapper.ClearAmbientConnection();
            }
        }

        public async Task RollbackAsync()
        {
            if (_efTransaction != null)
            {
                await _efTransaction.RollbackAsync();
                _efTransaction.Dispose();
                _efTransaction = null;
            }
            _dapper.ClearAmbientConnection();
        }

        public IDbConnection? GetDbConnection()
        {
            // Retornamos la conexión subyacente del DbContext
            return _context.Database.GetDbConnection();
        }

        public IDbTransaction? GetDbTransaction()
        {
            return _efTransaction?.GetDbTransaction();
        }

        #endregion
    }
}
