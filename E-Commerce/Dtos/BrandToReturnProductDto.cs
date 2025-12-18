namespace E_Commerce.Dtos
{
    public class BrandToReturnProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public IReadOnlyList<ProductToReturnDto> Products { get; set; }
    }
}
