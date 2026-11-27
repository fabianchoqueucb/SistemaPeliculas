using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.QueryFilters;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface IFilmingLocationService
    {
        Task<IEnumerable<FilmingLocation>> GetAllFilmingLocationsAsync(FilmingLocationQueryFilters? filters);
        Task<FilmingLocation?> GetFilmingLocationByIdAsync(int id);
        Task InsertFilmingLocation(FilmingLocation filmingLocation);
        Task UpdateFilmingLocation(FilmingLocation filmingLocation);
        Task DeleteFilmingLocation(int id);
    }
}
