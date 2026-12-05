using System.ComponentModel.DataAnnotations;

namespace FrontedBlazor.Models
{
    public class Country
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Country Name is required property.")]
        [StringLength(100)]
        public required string Name { get; set; }
    }
}
