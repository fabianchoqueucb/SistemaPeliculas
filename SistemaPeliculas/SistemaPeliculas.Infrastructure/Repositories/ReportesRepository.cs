using SistemaPeliculas.Core.CustomEntities.Reporteria;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Queries;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class ReportesRepository : IReportesRepository
    {
        private readonly IDapperContext _dapper;
        public ReportesRepository(IDapperContext dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<ActorMasPremiado>> GetActoresMasPremiadosAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<ActorMasPremiado>(
                    Reportes.actoresMasPremiadosMySql, new { Limit = limit });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<PeliculaMasCanciones>> GetPeliculasMasCancionesAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<PeliculaMasCanciones>(
                    Reportes.peliculasMasCancionesMySql, new { Limit = limit });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<PaisLocaciones>> GetPaisesLocacionesAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<PaisLocaciones>(
                    Reportes.paisesLocacionesMySql, new { Limit = limit });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
