namespace E_Commerce.Dtos
{
    public class CategoryToReturnProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public IReadOnlyList<ProductToReturnDto> Products { get; set; }
    }
}
