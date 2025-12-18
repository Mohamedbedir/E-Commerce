namespace E_Commerce.Dtos
{
    public class OrderItemDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string PictureURL { get; set; }

        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}