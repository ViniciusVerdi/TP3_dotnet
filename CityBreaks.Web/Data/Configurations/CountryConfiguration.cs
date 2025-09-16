using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(c => c.CountryName)
                   .HasMaxLength(100)
                   .HasColumnName("Name");

            builder.HasData(
               new Country { Id = 1, CountryName = "Brasil" , CountryCode="55"},
               new Country { Id = 2, CountryName = "Estados Unidos", CountryCode = "05" },
               new Country { Id = 3, CountryName = "Espanha", CountryCode = "34" }
           );
        }
    }
}
