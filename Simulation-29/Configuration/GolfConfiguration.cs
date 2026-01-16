using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulation_29.Models;

namespace Simulation_29.Configuration
{
    public class GolfConfiguration : IEntityTypeConfiguration<Golf>
    {
        public void Configure(EntityTypeBuilder<Golf> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Location).IsRequired().HasMaxLength(256);
            builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.Ticket).IsRequired().HasPrecision(10, 2);
            builder.ToTable(opt =>
            {
                opt.HasCheckConstraint("CK_Golf_Ticket", "[Ticket]>0");
            });
            builder.HasOne(x => x.Category).WithMany(x => x.Golves).HasForeignKey(x => x.CategoryId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
