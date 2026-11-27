namespace SistemaPeliculas.Core.Entities
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime ReleaseDate { get; set; }
        public string Length { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
        public virtual ICollection<MovieCast> MovieCasts { get; set; } = new List<MovieCast>();
        public virtual ICollection<Award> Awards { get; set; } = new List<Award>();
        public virtual ICollection<Soundtrack> Soundtracks { get; set; } = new List<Soundtrack>();
        public virtual ICollection<FilmingLocation> FilmingLocations { get; set; } = new List<FilmingLocation>();
    }
}
