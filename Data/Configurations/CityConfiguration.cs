using BlazorApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorApp1.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.HasOne(c => c.Province).WithMany(p => p.Cities).HasForeignKey(c => c.ProvinceId);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(50);
        }
    }
}
