using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface ISoundtrackService
    {
        Task<IEnumerable<Soundtrack>> GetAllSoundtracksAsync(SoundtrackQueryFilters? filters);
        Task<Soundtrack?> GetSoundtrackByIdAsync(int id);
        Task InsertSoundtrack(Soundtrack soundtrack);
        Task UpdateSoundtrack(Soundtrack soundtrack);
        Task DeleteSoundtrack(int id);
    }
}
