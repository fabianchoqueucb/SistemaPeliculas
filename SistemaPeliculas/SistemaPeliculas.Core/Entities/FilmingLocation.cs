namespace SistemaPeliculas.Core.Entities
{
    public partial class FilmingLocation : BaseEntity
    {
        //public int Id { get; set; }

        public int MovieId { get; set; }

        public string PlaceName { get; set; } = null!;

        public string City { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string LocationType { get; set; } = null!;

        public DateTime ShootingStartDate { get; set; }

        public DateTime ShootingEndDate { get; set; }

        public string SceneDescription { get; set; } = null!;

        public virtual Movie Movie { get; set; } = null!;
    }
}
