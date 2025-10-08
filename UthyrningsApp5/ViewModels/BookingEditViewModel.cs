using System.ComponentModel.DataAnnotations;

namespace UthyrningsApp5.ViewModels
{
    public class BookingEditViewModel
    {
        public int Id { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
