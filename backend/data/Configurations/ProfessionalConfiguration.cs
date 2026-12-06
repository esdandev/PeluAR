using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Configurations;

public sealed class ProfessionalConfiguration : IEntityTypeConfiguration<Professional>
{
    public void Configure(EntityTypeBuilder<Professional> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.HasOne<Branch>().WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Services)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "professional_services",
                join => join.HasOne<Service>().WithMany().HasForeignKey("service_id"),
                join => join.HasOne<Professional>().WithMany().HasForeignKey("professional_id"),
                join => join.HasKey("professional_id", "service_id"));
        builder.HasIndex(x => x.BranchId);
    }
}
