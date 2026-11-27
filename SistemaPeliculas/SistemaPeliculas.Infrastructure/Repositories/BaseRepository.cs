using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly PeliculasContext _context; //Base de datos
        protected readonly DbSet<T> _entities; //Tablas

        public BaseRepository(PeliculasContext context)
        {
            _context = context;
            _entities = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _entities.ToListAsync();
        }

        public async Task<T?> GetById(int id)
        {
            return await _entities.FindAsync(id);
        }

        public async Task Add(T entity)
        {
            await _entities.AddAsync(entity); //Insert
            //El SaveChanges lo controla el UnitOfWork
        }

        public async Task Update(T entity)
        {
            _entities.Update(entity);
            //El SaveChanges lo controla el UnitOfWork
        }

        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            if (entity != null)
            {
                _entities.Remove(entity);
            }
            //El SaveChanges lo controla el UnitOfWork
        }
    }
}
