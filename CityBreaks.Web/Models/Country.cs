using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class Country
    {
        //[Key]
        public int Id { get; set; }

        //[Required(ErrorMessage ="O código do páis é obrigatório!")]
        public string CountryCode { get; set; }        
        
        //[Required(ErrorMessage ="O código do páis é obrigatório!")]
        public string CountryName { get; set; }

        public List<City> Cities { get; set; }

    }
}
