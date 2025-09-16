using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class City
    {
        //[Key]
        public int Id { get; set; }

        //[Required(ErrorMessage = "O nome da cidade é obrigatório!")]
        public string Name { get; set; }

        //[Required(ErrorMessage = "O ID do páis é obrigatório!")]
        public int CountryId { get; set; }

        public Country Country { get; set; }
        public List<Property> Properties { get; set; }
    }
}
