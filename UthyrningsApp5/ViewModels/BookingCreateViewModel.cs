using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace UthyrningsApp5.ViewModels
{
    public class BookingCreateViewModel
    {
        [Required]
        public int CustomerId { get; set; }
        [Required]
        public int CarId { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Startdatum")]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Slutdatum")]
        public DateTime EndDate { get; set; }

        public List<string> ImageUrls { get; set; } = new();
        
        // För att fylla dropdowns i GET‑actionen
        [ValidateNever]
        public IEnumerable<SelectListItem> Cars { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Customers { get; set; }
    }
}
