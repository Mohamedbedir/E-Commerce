using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class DeliveryMethodDto
    {
        [Required]
        public string ShortName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public decimal Cost { get; set; }
        [Required]
        public string DeliveryTime { get; set; }
    }
}
