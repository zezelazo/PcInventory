using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class MainBoardConfiguration : IEntityTypeConfiguration<MainBoard>
{
    public void Configure(EntityTypeBuilder<MainBoard> builder)
    {
        builder.ToTable("MainBoards");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Brand).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Model).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MaxRamGb).IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.HasIndex(x => new { x.Brand, x.Model });
    }
}
