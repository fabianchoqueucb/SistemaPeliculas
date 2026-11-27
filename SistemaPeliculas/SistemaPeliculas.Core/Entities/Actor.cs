namespace SistemaPeliculas.Core.Entities
{
    public partial class Actor : BaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<MovieCast> MovieCasts { get; set; } = new List<MovieCast>();

        public virtual ICollection<Award> Awards { get; set; } = new List<Award>();
    }
}

