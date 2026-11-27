namespace SistemaPeliculas.Core.Entities
{
    public partial class Soundtrack : BaseEntity
    {
        //public int Id { get; set; }

        public int MovieId { get; set; }

        public string SongTitle { get; set; } = null!;

        public string Artist { get; set; } = null!;

        public string Composer { get; set; } = null!;

        public string Duration { get; set; } = null!;

        public int AppearanceMinute { get; set; }

        public string TrackType { get; set; } = null!;

        public virtual Movie Movie { get; set; } = null!;
    }
}
