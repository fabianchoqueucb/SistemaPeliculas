using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Helpers;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class ReviewService : IReviewService
    {
        public readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync(ReviewQueryFilters? filters)
        {
            var reviews = await _unitOfWork.ReviewRepository.GetAllReviewsAsync();

            if (filters.UserId != null)
            {
                reviews = reviews.Where(x => x.UserId == filters.UserId);
            }
            if (filters.MovieId != null)
            {
                reviews = reviews.Where(x => x.MovieId == filters.MovieId);
            }
            if (filters.Date != null)
            {
                string fechaAux = Procesos.ParseFechaFlexible(filters.Date);
                if (fechaAux != null)
                {
                    reviews = reviews.Where(x => x.Date.ToShortDateString() ==
                        Convert.ToDateTime(fechaAux).ToShortDateString());
                }
            }

            return reviews;
        }

        public async Task<Review?> GetReviewByIdAsync(int id)
        {
            return await _unitOfWork.ReviewRepository.GetReviewByIdAsync(id);
        }

        public async Task<IEnumerable<Review>> GetReviewsByMovieAsync(int movieId)
        {
            return await _unitOfWork.ReviewRepository.GetReviewsByMovieAsync(movieId);
        }

        public async Task InsertReview(Review review)
        {
            //1. Validar que el usuario exista
            var user = await _unitOfWork.UserRepository.GetById(review.UserId ?? 0);
            if (user == null)
                throw new BusinessException("El usuario no existe");

            //2. Validar que la película exista
            var movie = await _unitOfWork.MovieRepository.GetById(review.MovieId ?? 0);
            if (movie == null)
                throw new BusinessException("La película no existe");

            //3. Validar que la película ya haya sido estrenada
            if (movie.ReleaseDate > DateTime.Today)
                throw new BusinessException("No se puede reseñar una película que todavía no se estrenó");

            //4. Validar calificación de 1 a 10
            if (review.Grade < 1 || review.Grade > 10)
                throw new BusinessException("La calificación debe estar entre 1 y 10");

            //5. Validar que no contenga palabras inapropiadas
            if (ContainsForbiddenContent(review.Description))
                throw new BusinessException("La reseña contiene palabras no permitidas");

            //6. Un usuario no puede reseñar dos veces la misma película
            if (await _unitOfWork.ReviewRepository.ExistsReviewAsync(review.UserId ?? 0, review.MovieId ?? 0))
                throw new BusinessException("El usuario ya publicó una reseña para esta película");

            review.Date = DateTime.Now;
            await _unitOfWork.ReviewRepository.Add(review);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateReview(Review review)
        {
            //1. La reseña debe existir
            var existing = await _unitOfWork.ReviewRepository.GetReviewByIdAsync(review.Id);
            if (existing == null)
                throw new BusinessException("La reseña no existe", HttpStatusCode.NotFound);

            //2. Solo el autor puede modificar su reseña
            if (existing.UserId != review.UserId)
                throw new BusinessException("Solo el autor puede modificar su reseña", HttpStatusCode.Forbidden);

            //3. Validar calificación de 1 a 10
            if (review.Grade < 1 || review.Grade > 10)
                throw new BusinessException("La calificación debe estar entre 1 y 10");

            //4. Validar que no contenga palabras inapropiadas
            if (ContainsForbiddenContent(review.Description))
                throw new BusinessException("La reseña contiene palabras no permitidas");

            // Solo se pueden editar la calificación y el texto (película, usuario y fecha no cambian)
            existing.Grade = review.Grade;
            existing.Description = review.Description;

            await _unitOfWork.ReviewRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteReview(int id)
        {
            //1. La reseña debe existir
            var review = await _unitOfWork.ReviewRepository.GetById(id);
            if (review == null)
                throw new BusinessException("La reseña no existe");

            await _unitOfWork.ReviewRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        // Lista de palabras o expresiones no permitidas
        public readonly string[] ForbiddenWords =
        {
            "violencia",
            "odio",
            "grosería",
            "discriminación",
            "basura",
            "idiota",
            "estupido"
        };

        public bool ContainsForbiddenContent(string? text)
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
