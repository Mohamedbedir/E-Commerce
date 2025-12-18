using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class CartItemDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string PictureURL { get; set; }
        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "the price mast be greater than Zeroo")]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public string Brand { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must at least one item")]
        public int Quantity { get; set; }
    }
}
