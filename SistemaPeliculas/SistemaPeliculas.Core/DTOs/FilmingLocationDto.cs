namespace SistemaPeliculas.Core.DTOs
{
    public class FilmingLocationDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public string PlaceName { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string LocationType { get; set; } = null!;
        public string ShootingStartDate { get; set; } = null!;
        public string ShootingEndDate { get; set; } = null!;
        public string SceneDescription { get; set; } = null!;
    }
}
