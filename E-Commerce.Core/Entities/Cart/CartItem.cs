namespace E_Commerce.Core.Entities.Cart
{
    public class CartItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureURL { get; set;}
        public string Brand { get; set;}  
        public string Category { get; set;}
        public int Quantity { get; set;}
    }
}