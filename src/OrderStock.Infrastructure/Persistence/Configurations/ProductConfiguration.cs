using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever(); //hiçbir değer almasın

            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x=>x.Sku).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.HasIndex(x => x.Sku).IsUnique();
        }
    }
}
