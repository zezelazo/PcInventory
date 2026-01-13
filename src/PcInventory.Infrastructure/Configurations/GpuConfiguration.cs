using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class GpuConfiguration : IEntityTypeConfiguration<Gpu>
{
    public void Configure(EntityTypeBuilder<Gpu> builder)
    {
        builder.ToTable("Gpus");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Brand).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Model).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MemoryGb).IsRequired();
        builder.Property(x => x.Family).HasMaxLength(100);

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.HasIndex(x => new { x.Brand, x.Model });
    }
}
