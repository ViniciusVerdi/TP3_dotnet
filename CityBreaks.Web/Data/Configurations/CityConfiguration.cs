using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.Property(c => c.Name)
                   .HasMaxLength(100)
                   .HasColumnName("Name");

            builder.HasData(
               new City { Id = 1, Name = "São Paulo", CountryId = 1 },
               new City { Id = 2, Name = "Nova Iorque", CountryId = 2 },
               new City { Id = 3, Name = "Madrid", CountryId = 3 }
           );
        }
    }
}
