using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member> 
    {
        public override void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
        }
    }
}
