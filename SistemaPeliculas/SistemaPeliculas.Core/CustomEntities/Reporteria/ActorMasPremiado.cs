namespace SistemaPeliculas.Core.CustomEntities.Reporteria
{
    public class ActorMasPremiado
    {
        public int ActorId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public int PremiosGanados { get; set; }
        public int Nominaciones { get; set; }
        public int PeliculasPremiadas { get; set; }
    }
}
