using AutoMapper;
using SistemaPeliculas.Core.CustomEntities.Reporteria;
using SistemaPeliculas.Core.DTOs.Reporteria;

namespace SistemaPeliculas.Infrastructure.Mappings
{
    public class ReportesProfile : Profile
    {
        public ReportesProfile()
        {
            CreateMap<ActorMasPremiado, ActorMasPremiadoDto>().ReverseMap();
            CreateMap<PeliculaMasCanciones, PeliculaMasCancionesDto>().ReverseMap();
            CreateMap<PaisLocaciones, PaisLocacionesDto>().ReverseMap();
        }
    }
}
