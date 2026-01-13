using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class RamConfiguration : IEntityTypeConfiguration<Ram>
{
    public void Configure(EntityTypeBuilder<Ram> builder)
    {
        builder.ToTable("Rams");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Capacity).IsRequired();
        builder.Property(x => x.Unit).HasMaxLength(5).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(50).IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.HasIndex(x => new { x.Capacity, x.Unit });
    }
}
