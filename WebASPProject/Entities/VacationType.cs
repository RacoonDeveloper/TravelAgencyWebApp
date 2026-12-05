using System.ComponentModel.DataAnnotations;

namespace WebASPProject.Entities
{
    public class VacationType
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public required string Name { get; set; }
    }
}
