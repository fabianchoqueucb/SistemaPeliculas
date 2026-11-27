namespace SistemaPeliculas.Core.DTOs
{
    public class AwardDto
    {
        public int Id { get; set; }
        public string AwardName { get; set; } = null!;
        public string Category { get; set; } = null!;
        public int Year { get; set; }
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public int? ActorId { get; set; }
        public string? ActorName { get; set; }
        public string Result { get; set; } = null!;
    }
}
