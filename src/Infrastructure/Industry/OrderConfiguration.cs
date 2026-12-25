using Domain.Industry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Industry;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.OrderId);

        builder.HasOne(o => o.ParentOrder)
            .WithMany(o => o.ChildrenOrders)
            .HasForeignKey(o => o.ParentOrderId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(o => o.ChildrenOrders)
            .WithOne(o => o.ParentOrder)
            .HasForeignKey(o => o.ParentOrderId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
