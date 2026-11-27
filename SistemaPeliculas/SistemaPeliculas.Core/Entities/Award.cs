namespace SistemaPeliculas.Core.Entities
{
    public partial class Award : BaseEntity
    {
        //public int Id { get; set; }

        public string AwardName { get; set; } = null!;

        public string Category { get; set; } = null!;

        public int Year { get; set; }

        public int MovieId { get; set; }

        public int? ActorId { get; set; }

        public string Result { get; set; } = null!;

        public virtual Movie Movie { get; set; } = null!;

        public virtual Actor? Actor { get; set; }
    }
}
