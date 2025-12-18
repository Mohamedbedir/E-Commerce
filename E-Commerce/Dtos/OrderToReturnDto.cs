using E_Commerce.Core.Entities.Order_Aggregate;

namespace E_Commerce.Dtos
{
    public class OrderToReturnDto
    {
        public int OrderId { get; set; }
        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; }
        public string Status { get; set; }

        public Address ShippingAddress { get; set; }  // one table with order

        public string DeliveryMethod { get; set; } //navigatinal property one

        public decimal DeliveryMethodCost { get; set; } // Foreign key 

        public ICollection<OrderItemDto> Items { get; set; } = new HashSet<OrderItemDto>(); //navigational property Many

        public decimal SubTotal { get; set; } // product price * count  without Delivery Charge

        //public decimal Total { get; set; }  // Driven Attribute 
        //[NotMapped]
        //public decimal Total => SubTotal + DeliveryMethod.Cost;
        //public decimal GetTotal()
        //    => SubTotal + DeliveryMethod.Cost;
        // [Required] //معناها كده ف ال .net 6
        public decimal TotalCost { get; set; }
        public string PaymentIntentId { get; set; }  // خااص بال Payment 
    }
}
