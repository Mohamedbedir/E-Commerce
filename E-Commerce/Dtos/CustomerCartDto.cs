using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class CustomerCartDto
    {
        [Required]
        public string Id { get; set; } // string because i will resev as a Guid
        public List<CartItemDto> Items { get; set; }
        
    }
}
