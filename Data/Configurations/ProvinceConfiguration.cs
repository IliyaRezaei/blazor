using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BlazorApp1.Entities;

namespace BlazorApp1.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Province>
    {
        public void Configure(EntityTypeBuilder<Province> builder)
        {
            builder.HasMany(p => p.Cities).WithOne(c => c.Province).HasForeignKey(c => c.ProvinceId);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
        }
    }
}
