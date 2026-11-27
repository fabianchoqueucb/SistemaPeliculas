using SistemaPeliculas.Core.CustomEntities.Reporteria;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IReportesService
    {
        Task<IEnumerable<ActorMasPremiado>> GetActoresMasPremiadosAsync(int limit = 10);
        Task<IEnumerable<PeliculaMasCanciones>> GetPeliculasMasCancionesAsync(int limit = 10);
        Task<IEnumerable<PaisLocaciones>> GetPaisesLocacionesAsync(int limit = 10);
    }
}
