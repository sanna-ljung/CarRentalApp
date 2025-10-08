namespace UthyrningsApp5.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Car Car { get; set; } = null!;
        public Customer Customer { get; set; }
    }
}
