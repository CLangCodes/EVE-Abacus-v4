using System;
using System.Collections.Generic;
using System.Text;
using Domain.Industry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Industry;

internal sealed class BlueprintConfiguration : IEntityTypeConfiguration<Blueprint>
{
    public void Configure(EntityTypeBuilder<Blueprint> builder)
    {
        builder.HasKey(b => b.TypeId);

        builder.HasMany(b => b.Materials)
            .WithOne()
            .HasForeignKey(m => m.TypeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Product)
            .WithOne()
            .HasForeignKey<Product>(p => p.TypeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
