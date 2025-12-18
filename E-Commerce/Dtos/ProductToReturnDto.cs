namespace E_Commerce.Dtos
{
    public class ProductToReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureURL { get; set; }

        public int ProductBrandId { get; set; }
        public string Brand {  get; set; }

        public int ProductCategoryId { get; set; }
        public string Category { get; set;}
    }
}
