using E_Commerce.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Repository.Data.Configuration
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(n => n.Name).IsRequired().HasMaxLength(50);

            builder.Property(d=>d.Description).IsRequired().HasMaxLength(150);

            builder.Property(p => p.Price).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasOne(c=>c.Category)
                .WithMany(p=>p.products)
                .HasForeignKey(f=>f.ProductCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b=>b.Brand)
                .WithMany(p=>p.products)
                .HasForeignKey(f=>f.ProductBrandId)
                .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(c => c.WishList)
            //    .WithMany(p => p.products)
            //    .HasForeignKey(w => w.WishListId)
            //    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
