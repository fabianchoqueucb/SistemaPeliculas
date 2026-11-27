namespace SistemaPeliculas.Core.DTOs.Reporteria
{
    public class ActorMasPremiadoDto
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public int PremiosGanados { get; set; }
        public int Nominaciones { get; set; }
        public int PeliculasPremiadas { get; set; }
    }
}
