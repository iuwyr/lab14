using System.ComponentModel.DataAnnotations;

namespace IndustrialSalesMaui.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(12)]
        public string? Inn { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }
    }
}
