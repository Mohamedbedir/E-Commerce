using E_Commerce.Core.Entities.Product;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.DTO
{
    public class ProductDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string PictureURL { get; set; }
        [Required]

        public int ProductBrandId { get; set; }
        [Required]

        public int ProductCategoryId { get; set; }
      
    }
}
