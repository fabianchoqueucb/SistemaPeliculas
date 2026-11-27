using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Infrastructure.Data.Configurations
{
    public class SoundtrackConfiguration : IEntityTypeConfiguration<Soundtrack>
    {
        public void Configure(EntityTypeBuilder<Soundtrack> entity)
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("soundtrack");

            entity.HasIndex(e => new { e.MovieId, e.SongTitle, e.Artist }, "UK_Soundtrack_Movie_Song_Artist").IsUnique();

            entity.Property(e => e.SongTitle).HasMaxLength(150);
            entity.Property(e => e.Artist).HasMaxLength(100);
            entity.Property(e => e.Composer).HasMaxLength(100);
            entity.Property(e => e.Duration).HasMaxLength(10);
            entity.Property(e => e.TrackType).HasMaxLength(20);

            entity.HasOne(d => d.Movie).WithMany(p => p.Soundtracks)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("FK_Soundtrack_Movie");
        }
    }
}
