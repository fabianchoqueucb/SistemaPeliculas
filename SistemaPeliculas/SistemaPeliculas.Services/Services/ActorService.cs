using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class ActorService : IActorService
    {
        public readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Actor>> GetActorsAsync(ActorQueryFilters? filters)
        {
            var actors = await _unitOfWork.ActorRepository.GetActorsWithMovieAsync();

            if (!string.IsNullOrWhiteSpace(filters.Name))
            {
                actors = actors.Where(x =>
                    x.FirstName.ToLower().Contains(filters.Name.ToLower()) ||
                    x.LastName.ToLower().Contains(filters.Name.ToLower()));
            }
            if (filters.MovieId != null && filters.MovieId > 0)
            {
                actors = actors.Where(x => x.MovieId == filters.MovieId);
            }

            return actors;
        }

        public async Task<Actor?> GetActorByIdAsync(int id)
        {
            return await _unitOfWork.ActorRepository.GetActorWithDetailsAsync(id);
        }

        public async Task InsertActor(Actor actor)
        {
            //1. Si se asocia a una película, el MovieId debe existir
            if (actor.MovieId.HasValue && actor.MovieId.Value > 0)
            {
                var movie = await _unitOfWork.MovieRepository.GetById(actor.MovieId.Value);
                if (movie == null)
                {
                    throw new BusinessException("La película especificada no existe");
                }
            }

            await _unitOfWork.ActorRepository.Add(actor);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateActor(Actor actor)
        {
            //1. El actor debe existir
            var existingActor = await _unitOfWork.ActorRepository.GetById(actor.Id);
            if (existingActor == null)
            {
                throw new BusinessException("El actor no existe");
            }

            //2. Si se asocia a una película, el MovieId debe existir
            if (actor.MovieId.HasValue && actor.MovieId.Value > 0)
            {
                var movie = await _unitOfWork.MovieRepository.GetById(actor.MovieId.Value);
                if (movie == null)
                {
                    throw new BusinessException("La película especificada no existe");
                }
            }

            // Actualizar campos sin modificar el ID
            existingActor.FirstName = actor.FirstName;
            existingActor.LastName = actor.LastName;
            existingActor.Email = actor.Email;
            existingActor.DateOfBirth = actor.DateOfBirth;
            existingActor.MovieId = actor.MovieId;
            existingActor.IsActive = actor.IsActive;

            await _unitOfWork.ActorRepository.Update(existingActor);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteActor(int id)
        {
            //1. El actor debe existir
            var actor = await _unitOfWork.ActorRepository.GetById(id);
            if (actor == null)
            {
                throw new BusinessException("El actor no existe", HttpStatusCode.NotFound);
            }

            await _unitOfWork.ActorRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
