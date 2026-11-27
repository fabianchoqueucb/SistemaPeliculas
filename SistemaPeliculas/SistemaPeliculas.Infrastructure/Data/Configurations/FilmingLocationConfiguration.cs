using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Infrastructure.Data.Configurations
{
    public class FilmingLocationConfiguration : IEntityTypeConfiguration<FilmingLocation>
    {
        public void Configure(EntityTypeBuilder<FilmingLocation> entity)
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("filming_location");

            entity.HasIndex(e => new { e.MovieId, e.PlaceName, e.City }, "UK_FilmingLocation_Movie_Place_City").IsUnique();

            entity.Property(e => e.PlaceName).HasMaxLength(150);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.LocationType).HasMaxLength(20);
            entity.Property(e => e.ShootingStartDate).HasColumnType("date");
            entity.Property(e => e.ShootingEndDate).HasColumnType("date");
            entity.Property(e => e.SceneDescription).HasMaxLength(500);

            entity.HasOne(d => d.Movie).WithMany(p => p.FilmingLocations)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("FK_FilmingLocation_Movie");
        }
    }
}
