using GymManagemntSystem.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagemntSystem.Configurations
{
    public class MemberConfiguration :  GymUserConfiguration<Member>,IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)

        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()").HasColumnName("JoinDate");
            base.Configure(builder);
        }
    }
}
