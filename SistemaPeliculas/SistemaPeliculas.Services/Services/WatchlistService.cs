using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class WatchlistService : IWatchlistService
    {
        public readonly IUnitOfWork _unitOfWork;

        public WatchlistService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Watchlist> AddToWatchlistAsync(int userId, int movieId)
        {
            //1. Validar que el usuario exista
            var user = await _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                throw new BusinessException("El usuario no existe");
            }

            //2. Validar que la película exista
            var movie = await _unitOfWork.MovieRepository.GetById(movieId);
            if (movie == null)
            {
                throw new BusinessException("La película no existe");
            }

            //3. Validar que no esté duplicado en la lista del usuario
            if (await _unitOfWork.WatchlistRepository.ExistsAsync(userId, movieId))
            {
                throw new BusinessException("La película ya se encuentra en la lista de seguimiento del usuario");
            }

            var watchlist = new Watchlist
            {
                UserId = userId,
                MovieId = movieId,
                DateAdded = DateTime.Now
            };

            await _unitOfWork.WatchlistRepository.Add(watchlist);
            await _unitOfWork.SaveChangesAsync();

            return await _unitOfWork.WatchlistRepository.GetByIdWithDetailsAsync(watchlist.Id) ?? watchlist;
        }

        public async Task<IEnumerable<Watchlist>> GetWatchlistByUserIdAsync(int userId)
        {
            //1. El usuario debe existir
            var user = await _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                throw new BusinessException("El usuario no existe");
            }

            return await _unitOfWork.WatchlistRepository.GetByUserIdAsync(userId);
        }

        public async Task DeleteWatchlistAsync(int id)
        {
            //1. El registro debe existir
            var watchlist = await _unitOfWork.WatchlistRepository.GetById(id);
            if (watchlist == null)
            {
                throw new BusinessException("El registro en la lista de seguimiento no existe", HttpStatusCode.NotFound);
            }

            await _unitOfWork.WatchlistRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
