using GymManagemntSystem.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagemntSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(t =>
            {
                builder.ToTable(t =>
                {
                    t.HasCheckConstraint("Session_CapacityConstraint", "[Capacity] BETWEEN 1 AND 25");

                    t.HasCheckConstraint("Session_StartEndCheck", "[EndTime] > [StartDate]");
                });
            });
            builder.HasOne(s => s.Trainer).
                WithMany(X => X.Sessions).
                OnDelete(DeleteBehavior.Restrict);


        }
    }
}
