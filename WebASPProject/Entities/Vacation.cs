using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebASPProject.Entities
{
    public class Vacation
    {
        public int Id { get; set; }

        //Navigation property 
        [ValidateNever]
        public VacationType? Type { get; set; } = null!;

        [ValidateNever]
        public Country? Country { get; set; } = null!;

        [ValidateNever]
        public Location? Location { get; set; } = null!;

        [Required]
        [Range(400, 40000)]
        public int Price { get; set; }

        [Required]
        [Range(1, 30)]
        public int Duration { get; set; }

        [Required]
        public DateOnly PublishDate { get; set; }

        //Foreign key property
        public int TypeId { get; set; }

        public int CountryId { get; set; }

        public int LocationId { get; set; }
    }
}
