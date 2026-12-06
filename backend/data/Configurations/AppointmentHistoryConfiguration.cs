using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Configurations;

public sealed class AppointmentHistoryConfiguration : IEntityTypeConfiguration<AppointmentHistory>
{
    public void Configure(EntityTypeBuilder<AppointmentHistory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasOne<Professional>().WithMany().HasForeignKey(x => x.PreviousProfessionalId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.AppointmentId);
    }
}
