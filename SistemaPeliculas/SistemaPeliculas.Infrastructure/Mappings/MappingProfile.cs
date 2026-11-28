using System.Globalization;
using AutoMapper;
using SistemaPeliculas.Core.CustomEntities;
using SistemaPeliculas.Core.DTOs;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Infrastructure.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Movie, MovieDto>().ReverseMap();

            CreateMap<Review, ReviewDto>()
                .ForMember(d => d.MovieId, o => o.MapFrom(s => s.MovieId ?? 0))
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.UserId ?? 0))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FirstName + " " + s.User.LastName : null));

            CreateMap<ReviewDto, Review>()
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());

            CreateMap<Comment, CommentDto>().ReverseMap();

            CreateMap<Actor, ActorDto>().ReverseMap();

            CreateMap<Watchlist, WatchlistDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FirstName + " " + s.User.LastName : null))
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie != null ? s.Movie.Title : null))
                .ForMember(d => d.MovieGenre, o => o.MapFrom(s => s.Movie != null ? s.Movie.Genre : null))
                .ForMember(d => d.MovieReleaseDate, o => o.MapFrom(s => s.Movie != null ? (DateTime?)s.Movie.ReleaseDate : null));

            CreateMap<WatchlistDto, Watchlist>()
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore());

            CreateMap<CrearWatchlistDto, Watchlist>()
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.DateAdded, o => o.Ignore());

            CreateMap<MovieCast, MovieCastDto>()
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie != null ? s.Movie.Title : null))
                .ForMember(d => d.ActorName, o => o.MapFrom(s => s.Actor != null ? s.Actor.FirstName + " " + s.Actor.LastName : null));

            CreateMap<MovieCastDto, MovieCast>()
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.Actor, o => o.Ignore());

            CreateMap<Award, AwardDto>()
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie != null ? s.Movie.Title : null))
                .ForMember(d => d.ActorName, o => o.MapFrom(s => s.Actor != null ? s.Actor.FirstName + " " + s.Actor.LastName : null));

            CreateMap<AwardDto, Award>()
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(d => d.Actor, o => o.Ignore());

            // Resultado del query Dapper (mismos nombres de propiedades que el DTO)
            CreateMap<AwardDetalle, AwardDto>();

            CreateMap<Security, SecurityDto>().ReverseMap();
            CreateMap<Security, SecurityResponseDto>();

            CreateMap<Soundtrack, SoundtrackDto>()
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie != null ? s.Movie.Title : null));

            CreateMap<SoundtrackDto, Soundtrack>()
                .ForMember(d => d.Movie, o => o.Ignore());

            CreateMap<FilmingLocation, FilmingLocationDto>()
                .ForMember(d => d.MovieTitle, o => o.MapFrom(s => s.Movie != null ? s.Movie.Title : null))
                .ForMember(dest => dest.ShootingStartDate,
                    opt => opt.ConvertUsing<DateTimeToStringConverter, DateTime>())
                .ForMember(dest => dest.ShootingEndDate,
                    opt => opt.ConvertUsing<DateTimeToStringConverter, DateTime>());

            CreateMap<FilmingLocationDto, FilmingLocation>()
                .ForMember(d => d.Movie, o => o.Ignore())
                .ForMember(dest => dest.ShootingStartDate,
                    opt => opt.ConvertUsing<StringToDateTimeConverter, string>())
                .ForMember(dest => dest.ShootingEndDate,
                    opt => opt.ConvertUsing<StringToDateTimeConverter, string>());
        }
    }

    public class DateTimeToStringConverter : IValueConverter<DateTime, string>
    {
        public string Convert(DateTime source, ResolutionContext context)
        {
            // Por defecto, convertir a formato completo sin AM/PM
            return source.ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        }
    }

    public class StringToDateTimeConverter : IValueConverter<string, DateTime>
    {
        public DateTime Convert(string source, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source))
                throw new ArgumentException("La fecha no puede estar vacía");

            // Limpiar y normalizar el string
            source = source.Trim();

            // Reemplazar variaciones de AM/PM
            source = source.Replace("a. m.", "AM")
                          .Replace("p. m.", "PM")
                          .Replace("a.m.", "AM")
                          .Replace("p.m.", "PM")
                          .Replace("am", "AM")
                          .Replace("pm", "PM");

            // Definir todos los formatos posibles
            string[] formats = new[]
            {
                "dd-MM-yyyy",                    // 18-11-2025
                "dd-MM-yyyy HH:mm:ss",           // 18-11-2025 20:01:11
                "dd-MM-yyyy hh:mm:ss tt",        // 18-11-2025 08:01:11 PM
                "dd-MM-yyyy H:mm:ss",            // 18-11-2025 20:01:11
                "dd-MM-yyyy h:mm:ss tt",         // 18-11-2025 8:01:11 PM
                "dd/MM/yyyy",                    // 18/11/2025
                "dd/MM/yyyy HH:mm:ss",           // 18/11/2025 20:01:11
                "dd/MM/yyyy hh:mm:ss tt",        // 18/11/2025 08:01:11 PM
                "yyyy-MM-dd",                    // 2025-11-18
                "yyyy-MM-dd HH:mm:ss",           // 2025-11-18 20:01:11
                "yyyy-MM-dd hh:mm:ss tt"         // 2025-11-18 08:01:11 PM
            };

            // Intentar parsear con los formatos definidos
            if (DateTime.TryParseExact(source, formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime result))
            {
                return result;
            }

            // Si no funciona con formatos exactos, intentar parseo genérico
            if (DateTime.TryParse(source, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }

            throw new FormatException($"No se pudo convertir la fecha '{source}' a DateTime. Formatos soportados: fecha, fecha y hora, fecha con AM/PM");
        }
    }
}
