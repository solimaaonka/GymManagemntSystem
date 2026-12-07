using GymManagemntSystem.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagemntSystem.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasOne(Ms=>Ms.Plan).
                WithMany(p=>p.PlanSubscriptions).
                HasForeignKey(Ms=>Ms.PlanId).
                OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(Ms => Ms.Member).
                WithMany(M => M.MemberShipSubscriptions).
                HasForeignKey(Ms => Ms.MemberId).
                OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x=>x.Status);

        }
    }
}
