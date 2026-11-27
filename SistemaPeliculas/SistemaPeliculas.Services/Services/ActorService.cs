using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Helpers;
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
            var actors = await _unitOfWork.ActorRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filters.Name))
            {
                actors = actors.Where(x =>
                    x.FirstName.ToLower().Contains(filters.Name.ToLower()) ||
                    x.LastName.ToLower().Contains(filters.Name.ToLower()));
            }

            return actors;
        }

        public async Task<Actor?> GetActorByIdAsync(int id)
        {
            return await _unitOfWork.ActorRepository.GetById(id);
        }

        public async Task InsertActor(Actor actor)
        {
            // Las películas en las que participa el actor se registran en el Reparto (api/moviecast)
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

            // Actualizar campos sin modificar el ID
            existingActor.FirstName = actor.FirstName;
            existingActor.LastName = actor.LastName;
            existingActor.Email = actor.Email;
            existingActor.DateOfBirth = actor.DateOfBirth;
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

            //2. No se puede eliminar un actor que tenga premios de actuación (Nominado o Ganador)
            var premiosActor = await _unitOfWork.AwardRepository.GetByActorAsync(id);
            if (premiosActor.Any(x => Procesos.EsCategoriaActuacion(x.Category)))
            {
                throw new BusinessException("No se puede eliminar un actor que tiene premios de actuación");
            }

            await _unitOfWork.ActorRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
