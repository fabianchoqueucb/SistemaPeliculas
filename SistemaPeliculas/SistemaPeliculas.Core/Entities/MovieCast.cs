namespace SistemaPeliculas.Core.Entities
{
    public partial class MovieCast : BaseEntity
    {
        //public int Id { get; set; }

        public int MovieId { get; set; }

        public int ActorId { get; set; }

        public string CharacterName { get; set; } = null!;

        public string CastRole { get; set; } = null!;

        public int CreditOrder { get; set; }

        public virtual Movie Movie { get; set; } = null!;

        public virtual Actor Actor { get; set; } = null!;
    }
}
