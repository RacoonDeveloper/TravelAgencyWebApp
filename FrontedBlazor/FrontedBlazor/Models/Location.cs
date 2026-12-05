using System.ComponentModel.DataAnnotations;

namespace FrontedBlazor.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Location Name is required property.")]
        [StringLength(100)]
        public required string Name { get; set; }
    }
}
