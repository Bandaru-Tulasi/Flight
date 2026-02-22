using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class FlightModel
    {
        [Key]  
        public int FlightId { get; set; }

        [Required]
        public string FlightNumber { get; set; } = "";

        [Required]
        public string From { get; set; } = "";

        [Required]
        public string To { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Range(1, 10000)]
        public decimal Price { get; set; }

        public string Slug =>
            FlightNumber.Replace(" ", "-").ToLower();
    }
}
