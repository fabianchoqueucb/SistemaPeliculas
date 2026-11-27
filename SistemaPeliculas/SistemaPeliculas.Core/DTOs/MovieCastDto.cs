namespace SistemaPeliculas.Core.DTOs
{
    public class MovieCastDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public int ActorId { get; set; }
        public string? ActorName { get; set; }
        public string CharacterName { get; set; } = null!;
        public string CastRole { get; set; } = null!;
        public int CreditOrder { get; set; }
    }
}
