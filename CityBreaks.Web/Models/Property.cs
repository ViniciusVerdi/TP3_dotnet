using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class Property
    {
        //[Key]
        public int Id { get; set; }

        //[Required(ErrorMessage = "O nome da propriedade é obrigatório!")]
        public string Name { get; set; } = string.Empty;

        //[Required(ErrorMessage = "O preço por noite da propriedade é obrigatório!")]
        public decimal PricePerNight { get; set; }

        //[Required(ErrorMessage = "O ID da cidade é obrigatório!")]
        public int CityId { get; set; } 

        public City City { get; set; } = null!;

        public DateTime? DeletedAt { get; set; }
    }
}
