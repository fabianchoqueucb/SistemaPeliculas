using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Api.Filters;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;
using SistemaPeliculas.Infrastructure.Mappings;
using SistemaPeliculas.Infrastructure.Repositories;
using SistemaPeliculas.Services.Interfaces;
using SistemaPeliculas.Services.Services;
using SistemaPeliculas.Services.Validators;

namespace SistemaPeliculas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configurar la BD MySql
            var connectionString = builder.Configuration.GetConnectionString("ConnectionMySql");
            builder.Services.AddDbContext<PeliculasContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            #endregion

            // Inyección de dependencias - Repositorio Genérico y Específicos
            // (Los repositorios ahora se obtienen desde el UnitOfWork)
            //builder.Services.AddTransient<IMovieRepository, MovieRepository>();
            //builder.Services.AddTransient<IReviewRepository, ReviewRepository>();
            //builder.Services.AddTransient<IUserRepository, UserRepository>();
            //builder.Services.AddTransient<IActorRepository, ActorRepository>();
            //builder.Services.AddTransient<IWatchlistRepository, WatchlistRepository>();
            builder.Services.AddTransient<ICommentRepository, CommentRepository>(); // lo usa CommentController directamente
            builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();

            // Inyección de dependencias - Capa de Servicios
            builder.Services.AddTransient<IMovieService, MovieService>();
            builder.Services.AddTransient<IReviewService, ReviewService>();
            builder.Services.AddTransient<IActorService, ActorService>();
            builder.Services.AddTransient<IWatchlistService, WatchlistService>();
            builder.Services.AddTransient<IMovieCastService, MovieCastService>();
            builder.Services.AddTransient<IAwardService, AwardService>();
            builder.Services.AddTransient<ISoundtrackService, SoundtrackService>();
            builder.Services.AddTransient<IFilmingLocationService, FilmingLocationService>();

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

            // Registrar Validadores de FluentValidator
            builder.Services.AddScoped<MovieDtoValidator>();
            builder.Services.AddScoped<CrearMovieDtoValidator>();
            builder.Services.AddScoped<ActualizarMovieDtoValidator>();
            builder.Services.AddScoped<CrearReviewDtoValidator>();
            builder.Services.AddScoped<ActualizarReviewDtoValidator>();
            builder.Services.AddScoped<CrearActorDtoValidator>();
            builder.Services.AddScoped<ActualizarActorDtoValidator>();
            builder.Services.AddScoped<CrearWatchlistDtoValidator>();
            builder.Services.AddScoped<CrearMovieCastDtoValidator>();
            builder.Services.AddScoped<ActualizarMovieCastDtoValidator>();
            builder.Services.AddScoped<CrearAwardDtoValidator>();
            builder.Services.AddScoped<ActualizarAwardDtoValidator>();
            builder.Services.AddScoped<CrearSoundtrackDtoValidator>();
            builder.Services.AddScoped<ActualizarSoundtrackDtoValidator>();
            builder.Services.AddScoped<CrearFilmingLocationDtoValidator>();
            builder.Services.AddScoped<ActualizarFilmingLocationDtoValidator>();

            var app = builder.Build();

            // Middleware global de manejo de excepciones
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
