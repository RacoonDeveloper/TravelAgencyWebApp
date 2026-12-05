using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace FrontedBlazor.Models
{
    public class Vacation
    {
        public int Id { get; set; }

        //Navigation property 
        [ValidateNever]
        public VacationType? Type { get; set; }

        [ValidateNever]
        public Country? Country { get; set; }

        [ValidateNever]
        public Location? Location { get; set; }

        [Required(ErrorMessage ="Price is required property.")]
        [Range(400, 40000)]
        public int Price { get; set; }

        [Required(ErrorMessage = "Duration is required property.")]
        [Range(1, 30)]
        public int Duration { get; set; }

        [Required(ErrorMessage = "PublishDate is required property.")]
        public DateOnly PublishDate { get; set; }

        //Foreign key property
        public int TypeId { get; set; }

        public int CountryId { get; set; }

        public int LocationId { get; set; }
    }
}
