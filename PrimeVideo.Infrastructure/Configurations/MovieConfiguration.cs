using PrimeVideo.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrimeVideo.Infrastructure.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Genre).IsRequired().HasMaxLength(50);
            builder.Property(m => m.ReleaseYear).IsRequired();
            builder.Property(m => m.Rating).IsRequired();
            builder.HasOne(m => m.User)
            .WithMany(u => u.Movies)
            .HasForeignKey(m => m.UserId);
        }
    }
}