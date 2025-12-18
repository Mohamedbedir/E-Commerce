using E_Commerce.Core.Entities.Order_Aggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Repository.Data.Configuration
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsOne(o => o.ShippingAddress, p => p.WithOwner());

            builder.HasOne(o => o.DeliveryMethod)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(s => s.Status).HasConversion(
                //store
                Ostatus => Ostatus.ToString(),
                //retreving
                status => (OrderStatus)Enum.Parse(typeof(OrderStatus), status)
                );

            builder.Property(s=>s.SubTotal).HasColumnType("decimal(18,2)");
        }
    }
}
