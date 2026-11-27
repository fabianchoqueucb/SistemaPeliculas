namespace SistemaPeliculas.Core.DTOs
{
    public class SoundtrackDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public string SongTitle { get; set; } = null!;
        public string Artist { get; set; } = null!;
        public string Composer { get; set; } = null!;
        public string Duration { get; set; } = null!;
        public int AppearanceMinute { get; set; }
        public string TrackType { get; set; } = null!;
    }
}
