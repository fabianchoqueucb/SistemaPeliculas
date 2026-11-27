using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.CustomEntities;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;
using SistemaPeliculas.Infrastructure.Queries;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class AwardRepository : BaseRepository<Award>, IAwardRepository
    {
        private readonly IDapperContext _dapper;

        public AwardRepository(PeliculasContext context,
            IDapperContext dapper)
            : base(context)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<AwardDetalle>> GetAllAwardsDapperAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<AwardDetalle>
                    (Primero.ultimosPremiosMySql, new { Limit = limit });
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<Award>> GetAllWithDetailsAsync()
        {
            return await _entities
                .Include(x => x.Movie)
                .Include(x => x.Actor)
                .ToListAsync();
        }

        public async Task<Award?> GetByIdWithDetailsAsync(int id)
        {
            return await _entities
                .Include(x => x.Movie)
                .Include(x => x.Actor)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Award>> GetByAwardCategoryYearAsync(string awardName, string category, int year)
        {
            return await _entities
                .Where(x => x.AwardName == awardName && x.Category == category && x.Year == year)
                .ToListAsync();
        }

        public async Task<IEnumerable<Award>> GetByMovieAndActorAsync(int movieId, int actorId)
        {
            return await _entities
                .Where(x => x.MovieId == movieId && x.ActorId == actorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Award>> GetByActorAsync(int actorId)
        {
            return await _entities.Where(x => x.ActorId == actorId).ToListAsync();
        }
    }
}
