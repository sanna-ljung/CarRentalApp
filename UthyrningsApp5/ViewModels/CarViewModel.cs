using System.ComponentModel.DataAnnotations;

namespace UthyrningsApp5.ViewModels
{
    public class CarViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Make { get; set; }

        [Required]
        public string Model { get; set; }

        [Required]
        public string Color { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        [Required]
        [Range(0, 10000)]
        public decimal PricePerDay { get; set; }

        [Display(Name = "Bild‑URL:er (komma‑separerade)")]
        public string ImageUrlsCsv { get; set; }
    }
}
