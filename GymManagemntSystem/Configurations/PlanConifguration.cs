using GymManagemntSystem.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagemntSystem.Configurations
{
    public class PlanConifguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("DurationDays_check","DurationDays between 1 AND 365");
            });
        }
    }
}
