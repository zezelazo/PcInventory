using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class PsuConfiguration : IEntityTypeConfiguration<Psu>
{
    public void Configure(EntityTypeBuilder<Psu> builder)
    {
        builder.ToTable("Psus");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Wattage).IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
