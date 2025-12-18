using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class OrderDto
    {
        [Required]
        public string BasketId { get; set; }
        [Required]
        public int deliveryMethod { get; set; }

        public AddressDto ShippingAddress { get; set; }
    }
}
