using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PcInventory.Application.ReadModels;

namespace PcInventory.Infrastructure.Configurations;

public sealed class ComputerReadViewConfiguration : IEntityTypeConfiguration<ComputerReadView>
{
    public void Configure(EntityTypeBuilder<ComputerReadView> builder)
    {
        builder.ToView("vw_computers_read");
        builder.HasKey(x => x.Id);
    }
}
