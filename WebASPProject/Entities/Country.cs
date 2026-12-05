using System.ComponentModel.DataAnnotations;

namespace WebASPProject.Entities
{
    public class Country
    {
        [Required]
        public int  Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }
    }
}
