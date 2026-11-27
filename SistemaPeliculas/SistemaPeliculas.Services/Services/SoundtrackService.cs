using System.Net;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Helpers;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.QueryFilters;
using SistemaPeliculas.Services.Interfaces;

namespace SistemaPeliculas.Services.Services
{
    public class SoundtrackService : ISoundtrackService
    {
        public readonly IUnitOfWork _unitOfWork;

        public SoundtrackService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Soundtrack>> GetAllSoundtracksAsync(SoundtrackQueryFilters? filters)
        {
            var soundtracks = await _unitOfWork.SoundtrackRepository.GetAllWithMovieAsync();

            if (filters.MovieId != null)
            {
                // Las canciones de una película se devuelven en el orden en que suenan
                soundtracks = soundtracks.Where(x => x.MovieId == filters.MovieId)
                    .OrderBy(x => x.AppearanceMinute);
            }
            if (!string.IsNullOrWhiteSpace(filters.Artist))
            {
                soundtracks = soundtracks.Where(x => x.Artist.ToLower()
                    .Contains(filters.Artist.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(filters.TrackType))
            {
                soundtracks = soundtracks.Where(x => x.TrackType.ToLower() == filters.TrackType.ToLower());
            }

            return soundtracks;
        }

        public async Task<Soundtrack?> GetSoundtrackByIdAsync(int id)
        {
            return await _unitOfWork.SoundtrackRepository.GetByIdWithMovieAsync(id);
        }

        public async Task InsertSoundtrack(Soundtrack soundtrack)
        {
            await ValidarReglasBandaSonora(soundtrack);

            await _unitOfWork.SoundtrackRepository.Add(soundtrack);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateSoundtrack(Soundtrack soundtrack)
        {
            //0. La canción debe existir
            var existing = await _unitOfWork.SoundtrackRepository.GetById(soundtrack.Id);
            if (existing == null)
                throw new BusinessException("La canción no existe", HttpStatusCode.NotFound);

            await ValidarReglasBandaSonora(soundtrack);

            existing.MovieId = soundtrack.MovieId;
            existing.SongTitle = soundtrack.SongTitle;
            existing.Artist = soundtrack.Artist;
            existing.Composer = soundtrack.Composer;
            existing.Duration = soundtrack.Duration;
            existing.AppearanceMinute = soundtrack.AppearanceMinute;
            existing.TrackType = soundtrack.TrackType;

            await _unitOfWork.SoundtrackRepository.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteSoundtrack(int id)
        {
            //0. La canción debe existir
            var soundtrack = await _unitOfWork.SoundtrackRepository.GetById(id);
            if (soundtrack == null)
                throw new BusinessException("La canción no existe", HttpStatusCode.NotFound);

            await _unitOfWork.SoundtrackRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task ValidarReglasBandaSonora(Soundtrack soundtrack)
        {
            //1. La película debe existir
            var movie = await _unitOfWork.MovieRepository.GetById(soundtrack.MovieId);
            if (movie == null)
                throw new BusinessException("La película no existe");

            //2. La película debe estar estrenada
            if (movie.ReleaseDate > DateTime.Today)
                throw new BusinessException("No se puede registrar la banda sonora de una película que todavía no se estrenó");

            //3. La misma canción (SongTitle + Artist) no puede repetirse en la misma película
            var cancionesPelicula = (await _unitOfWork.SoundtrackRepository.GetByMovieAsync(soundtrack.MovieId))
                .Where(x => x.Id != soundtrack.Id);
            if (cancionesPelicula.Any(x => x.SongTitle.ToLower() == soundtrack.SongTitle.ToLower()
                                        && x.Artist.ToLower() == soundtrack.Artist.ToLower()))
                throw new BusinessException("Esta canción ya está registrada en la banda sonora de la película");

            //4. El minuto de aparición no puede superar la duración de la película ("#h #m")
            var duracionPelicula = Procesos.ConvertirDuracionPeliculaAMinutos(movie.Length);
            if (duracionPelicula == null)
                throw new BusinessException($"La duración de la película '{movie.Length}' no tiene el formato #h #m");

            if (soundtrack.AppearanceMinute > duracionPelicula)
                throw new BusinessException($"El minuto de aparición ({soundtrack.AppearanceMinute}) supera la duración de la película ({duracionPelicula} minutos)");

            //5. La duración de la canción tiene formato "m:ss" y es mayor a 0
            var duracionCancion = Procesos.ConvertirDuracionCancionASegundos(soundtrack.Duration);
            if (duracionCancion == null)
                throw new BusinessException("La duración de la canción debe tener el formato m:ss (ej: 3:45)");

            if (duracionCancion <= 0)
                throw new BusinessException("La duración de la canción debe ser mayor a 0");
        }
    }
}
