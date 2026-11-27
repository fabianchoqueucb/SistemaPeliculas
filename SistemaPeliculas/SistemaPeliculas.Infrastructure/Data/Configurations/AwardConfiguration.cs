using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaPeliculas.Core.Entities;

namespace SistemaPeliculas.Infrastructure.Data.Configurations
{
    public class AwardConfiguration : IEntityTypeConfiguration<Award>
    {
        public void Configure(EntityTypeBuilder<Award> entity)
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("award");

            entity.HasIndex(e => e.MovieId, "FK_Award_Movie");

            entity.HasIndex(e => e.ActorId, "FK_Award_Actor");

            entity.Property(e => e.AwardName).HasMaxLength(100);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Result).HasMaxLength(20);

            entity.HasOne(d => d.Movie).WithMany(p => p.Awards)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("FK_Award_Movie");

            entity.HasOne(d => d.Actor).WithMany(p => p.Awards)
                .HasForeignKey(d => d.ActorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Award_Actor");
        }
    }
}
