using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class GymUserConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property(x => x.Name)
            .HasColumnType("varchar")
            .HasMaxLength(50); 

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ComplexProperty(x => x.Address);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CheckEmail", "Email LIKE '_%@_%._%'");
                tb.HasCheckConstraint(
                    "CheckPhone",
                    "Len(Phone) = 11 And (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%')");
            });
        }
    }
}
