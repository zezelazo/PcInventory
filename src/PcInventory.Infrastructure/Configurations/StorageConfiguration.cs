using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class StorageConfiguration : IEntityTypeConfiguration<Storage>
{
    public void Configure(EntityTypeBuilder<Storage> builder)
    {
        builder.ToTable("Storages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CapacityValue).IsRequired();
        builder.Property(x => x.CapacityUnit).HasMaxLength(5).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(100).IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.HasIndex(x => new { x.CapacityValue, x.CapacityUnit });
    }
}
