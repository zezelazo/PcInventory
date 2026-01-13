using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Configurations;

public sealed class ComputerConfiguration : IEntityTypeConfiguration<Computer>
{
    public void Configure(EntityTypeBuilder<Computer> builder)
    {
        builder.ToTable("Computers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.WeightKg)
            .HasPrecision(10, 3)
            .IsRequired();

        builder.Property(x => x.WeightUnit)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("xmin")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.HasOne(x => x.Ram).WithMany().HasForeignKey(x => x.RamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Storage).WithMany().HasForeignKey(x => x.StorageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MainBoard).WithMany().HasForeignKey(x => x.MainBoardId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Gpu).WithMany().HasForeignKey(x => x.GpuId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Psu).WithMany().HasForeignKey(x => x.PsuId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Processor).WithMany().HasForeignKey(x => x.ProcessorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.Computers)
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CreatedAt);

        builder.HasIndex(x => new { x.CreatedAt, x.Id })
            .IsDescending(true, true)
            .HasDatabaseName("IX_Computers_Keyset");

        builder.HasIndex(x => new { x.CreatedByUserId, x.CreatedAt, x.Id })
            .IsDescending(false, true, true)
            .HasDatabaseName("IX_Computers_User_Keyset");
    }
}
