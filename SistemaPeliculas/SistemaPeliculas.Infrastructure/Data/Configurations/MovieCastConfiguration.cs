using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Infrastructure.Data.Configurations
{
    public class MovieCastConfiguration : IEntityTypeConfiguration<MovieCast>
    {
        public void Configure(EntityTypeBuilder<MovieCast> entity)
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("movie_cast");

            entity.HasIndex(e => e.ActorId, "FK_MovieCast_Actor");

            entity.HasIndex(e => new { e.MovieId, e.ActorId }, "UK_MovieCast_Movie_Actor").IsUnique();

            entity.HasIndex(e => new { e.MovieId, e.CreditOrder }, "UK_MovieCast_Movie_CreditOrder").IsUnique();

            entity.Property(e => e.CharacterName).HasMaxLength(100);
            entity.Property(e => e.CastRole).HasMaxLength(20);

            entity.HasOne(d => d.Movie).WithMany(p => p.MovieCasts)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("FK_MovieCast_Movie");

            entity.HasOne(d => d.Actor).WithMany(p => p.MovieCasts)
                .HasForeignKey(d => d.ActorId)
                .HasConstraintName("FK_MovieCast_Actor");
        }
    }
}
