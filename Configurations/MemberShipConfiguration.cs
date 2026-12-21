using GymManagementSystemGroup03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemGroup03.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasOne(ms => ms.Plan)
                   .WithMany(p => p.PlanSubscriptions)
                   .HasForeignKey(ms => ms.PlanId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.Member)
                   .WithMany(m => m.MemberShipSubscriptions)
                   .HasForeignKey(ms => ms.MemberId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.Status);
        }
    }
}
