using Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Companies.Infractructure.Data.Configurations;

public class EmployeeConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(e => e.Age)
            .IsRequired();

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(e => e.CompanyId)
            .IsRequired();

        builder.Property(e => e.RefreshToken)
            .HasMaxLength(512);
    }
}
