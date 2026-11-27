using SistemaPeliculas.Core.CustomEntities.Reporteria;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class ReportesService : IReportesService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ReportesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ActorMasPremiado>> GetActoresMasPremiadosAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository.GetActoresMasPremiadosAsync(limit);
        }

        public async Task<IEnumerable<PeliculaMasCanciones>> GetPeliculasMasCancionesAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository.GetPeliculasMasCancionesAsync(limit);
        }

        public async Task<IEnumerable<PaisLocaciones>> GetPaisesLocacionesAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository.GetPaisesLocacionesAsync(limit);
        }
    }
}
