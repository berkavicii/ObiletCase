using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ObiletCase.ViewModels
{
    public class SearchViewModel
    {
        [Required]
        [Display(Name = "Nereden")]
        public int? OriginId { get; set; }

        [Required]
        [Display(Name = "Nereye")]
        public int? DestinationId { get; set; }

        [Required]
        [Display(Name = "Tarih")]
        public DateTime DepartureDate { get; set; }

        public List<SelectListItem> Locations { get; set; } = new();
    }
}