using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.Domain.Entities.Mappers
{
    public class CustomerMap : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(x => x.Id);

            builder.Property(c => c.CompanyName)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(c => c.Id).HasColumnName("Id");
            builder.Property(c => c.CompanyName).HasColumnName("Company");

            builder.Property(c => c.City).HasColumnName("City");

            builder.Property(c => c.ContactName)
                .HasMaxLength(40)
                .HasDefaultValue("no-contact");

            builder.HasIndex(c => c.SeriaNo)
                .IsUnique();

            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
