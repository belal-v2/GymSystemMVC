using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class GymUserConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.ComplexProperty(x => x.Address);
        }
    }
}
