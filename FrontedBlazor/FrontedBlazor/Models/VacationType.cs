using System.ComponentModel.DataAnnotations;

namespace FrontedBlazor.Models
{
    public class VacationType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vacationtype Name is required property.")]
        [StringLength(80)]
        public required string Name { get; set; }
    }
}
