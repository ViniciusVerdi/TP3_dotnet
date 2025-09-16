using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.Property(p => p.Name)
                   .HasMaxLength(200)
                   .HasColumnName("Name");

            builder.HasData(
                new Property { Id = 1, Name = "Apartamento Central", CityId = 1 },
                new Property { Id = 2, Name = "Hotel Central", CityId = 2 },
                new Property { Id = 3, Name = "Cobertura Moderna", CityId = 3 }
            );
        }
    }
}
