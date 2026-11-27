using SistemaPeliculas.Core.CustomEntities;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IAwardService
    {
        Task<IEnumerable<Award>> GetAllAwardsAsync(AwardQueryFilters? filters);
        Task<IEnumerable<AwardDetalle>> GetAllAwardsDapperAsync(int limit = 10);
        Task<Award?> GetAwardByIdAsync(int id);
        Task InsertAward(Award award);
        Task UpdateAward(Award award);
        Task DeleteAward(int id);
    }
}
