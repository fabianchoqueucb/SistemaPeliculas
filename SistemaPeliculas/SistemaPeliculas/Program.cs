using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaPeliculas.Api.Filters;
using SistemaPeliculas.Core.CustomEntities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Core.Services;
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
            builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            builder.Services.AddScoped<IDapperContext, DapperContext>();
            builder.Services.AddTransient<IReportesService, ReportesService>();
            builder.Services.AddTransient<IReportesRepository, ReportesRepository>();

            // Inyección de dependencias - Capa de Servicios
            builder.Services.AddTransient<IMovieService, MovieService>();
            builder.Services.AddTransient<IReviewService, ReviewService>();
            builder.Services.AddTransient<IActorService, ActorService>();
            builder.Services.AddTransient<IWatchlistService, WatchlistService>();
            builder.Services.AddTransient<IMovieCastService, MovieCastService>();
            builder.Services.AddTransient<IAwardService, AwardService>();
            builder.Services.AddTransient<ISoundtrackService, SoundtrackService>();
            builder.Services.AddTransient<IFilmingLocationService, FilmingLocationService>();
            builder.Services.AddTransient<ISecurityService, SecurityService>();
            builder.Services.AddSingleton<IPasswordService, PasswordService>();

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            // Mapear la sección PasswordOptions de appsettings a la clase PasswordOptions
            builder.Services.Configure<PasswordOptions>
                (builder.Configuration.GetSection("PasswordOptions"));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //Configurar JWT
            builder.Services.AddAuthentication(options =>
            {
                /*Esquema por defecto para autenticar (identificar quién es el usuario).
                 * DefaultAuthenticateScheme → Esquema por defecto para autenticar (identificar quién es el usuario).
                 * JwtBearerDefaults.AuthenticationScheme → Equivale al string "Bearer".
                 * Significado: "Cuando llegue una petición, usa JWT Bearer para identificar al usuario"
                 * */
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;
                /*DefaultChallengeScheme → Esquema por defecto cuando se desafía al usuario (por ejemplo,
                 * si intenta acceder a algo sin estar autenticado).
                 * Si no hay token o es inválido, el sistema responderá con un desafío típico de JWT (401 Unauthorized)
                 * */
                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    //TokenValidationParameters → Objeto que contiene todas las reglas de validación para un token JWT.
                    new TokenValidationParameters
                    {
                        //Valida el emisor (iss) → Verifica que el token haya sido emitido por un servidor de confianza. Evita que alguien use tokens creados por otro sistema.
                        ValidateIssuer = true,
                        //Verifica que el token esté dirigido a esta API. Evita que un token para otro servicio(ej: un frontend) sea aceptado aquí.
                        ValidateAudience = true,
                        //Comprueba que el token no haya expirado y que su "no válido antes de" sea correcto. Es la razón por la que los tokens dejan de funcionar automáticamente después de X tiempo.
                        ValidateLifetime = true,
                        //Verifica que el token no haya sido modificado. Usa la clave secreta para asegurar que el token es genuino y no manipulado.
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Authentication:Issuer"],
                        ValidAudience = builder.Configuration["Authentication:Audience"],
                        /*SymmetricSecurityKey → Clave simétrica (misma clave para firmar y verificar).
                         * Encoding.UTF8.GetBytes(...) → Convierte la clave(string) en bytes.
                         * builder.Configuration["Authentication:SecretKey"] → Lee la clave desde appsettings.json(ej: "miSuperSecretoLargo123!").
                        */
                        IssuerSigningKey = new SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(
                                builder.Configuration["Authentication:SecretKey"]
                            )
                        )
                    };
            });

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
            builder.Services.AddScoped<CrearSecurityDtoValidator>();

            var app = builder.Build();

            // Middleware global de manejo de excepciones
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapGet("/health", () => Results.Ok(new
            {
                status = "healthy",
                environment = app.Environment.EnvironmentName
            })).AllowAnonymous();

            app.Run();
        }
    }
}
