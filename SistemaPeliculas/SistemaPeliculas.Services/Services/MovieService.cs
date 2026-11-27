using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class MovieService : IMovieService
    {
        public readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync(MovieQueryFilters? filters)
        {
            var movies = await _unitOfWork.MovieRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filters.Title))
            {
                movies = movies.Where(x => x.Title.ToLower()
                    .Contains(filters.Title.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(filters.Genre))
            {
                movies = movies.Where(x => x.Genre.ToLower()
                    .Contains(filters.Genre.ToLower()));
            }

            return movies.OrderBy(x => x.Title);
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _unitOfWork.MovieRepository.GetById(id);
        }

        public async Task InsertMovie(Movie movie)
        {
            //1. Validar que no se repita el título
            if (await _unitOfWork.MovieRepository.ExistsTitleAsync(movie.Title))
                throw new BusinessException($"Ya existe una película con el título '{movie.Title}'");

            //2. Validar que la fecha de estreno no sea anterior a los inicios del cine (1895)
            if (movie.ReleaseDate < new DateTime(1895, 12, 28))
                throw new BusinessException("La fecha de estreno no puede ser anterior al 28/12/1895");

            //3. No permitir contenido o palabras prohibidas en la descripción
            if (ContainsForbiddenContent(movie.Description))
                throw new BusinessException("La descripción contiene palabras no permitidas");

            await _unitOfWork.MovieRepository.Add(movie);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateMovie(Movie movie)
        {
            await _unitOfWork.MovieRepository.Update(movie);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteMovie(int id)
        {
            var movie = await _unitOfWork.MovieRepository.GetById(id);
            if (movie == null)
                throw new BusinessException("La película no existe");

            await _unitOfWork.MovieRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        // Lista de palabras o expresiones no permitidas
        public readonly string[] ForbiddenWords =
        {
            "violencia",
            "odio",
            "grosería",
            "discriminación",
            "piratería"
        };

        public bool ContainsForbiddenContent(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;

            foreach (var word in ForbiddenWords)
            {
                if (text.Contains(word, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
