using GymManagementSystemGroup03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemGroup03.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityConstraint", "Capacity between 1 AND 25");
                t.HasCheckConstraint("Session_StartEndCheck", "EndDate>StartDate");
            });

            builder.HasOne(x => x.Trainer)
                   .WithMany(x => x.Sessions)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
