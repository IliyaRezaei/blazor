using BlazorApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorApp1.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasOne(c => c.Group).WithMany(Group => Group.Customers).HasForeignKey(c => c.GroupId);
            builder.HasMany(c => c.PhoneNumbers).WithOne(p => p.Customer).HasForeignKey(p => p.CustomerId);
            builder.OwnsOne(c => c.Address);
            builder.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(c => c.LastName).IsRequired().HasMaxLength(50);
        }
    }
}
