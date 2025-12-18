using E_Commerce.Core;
using E_Commerce.Core.Entities.Order_Aggregate;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Repository.Contracts;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.OrderSpec;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICartRepository cartRepository;

        public OrderService(IUnitOfWork unitOfWork ,ICartRepository cartRepository)
        {
            this.unitOfWork = unitOfWork;
            this.cartRepository = cartRepository;
        }
        public async Task<Order?> CreateOrderAsync(string BuyerEmail, string BasketId, int deliveryMethod, Address ShippingAddress)
        {
            var Basket=await cartRepository.GetCartByIdAsync(BasketId);

            var OrderItems= new List<OrderItem>();   
            if(Basket?.Items?.Count>0)
            {
                foreach (var item in Basket.Items)
                {
                    var product = await unitOfWork.Repository<Product>().GetEntityByIdAsync(item.Id);
                    var ProductOrderItem=new ProductItemedOrder(product.Id, product.Name,product.PictureURL);
                    var orderitem = new OrderItem(ProductOrderItem, product.Price, item.Quantity);
                    OrderItems.Add(orderitem);
                }
            }

            var subTotal= OrderItems.Sum(orderItem => orderItem.Price * orderItem.Quantity);

            var DeliveryMethod = await unitOfWork.Repository<DeliveryMethod>().GetEntityByIdAsync(deliveryMethod);
            var PaymentIntentId = "13aw7wd4";
            var order = new Order(BuyerEmail,ShippingAddress,DeliveryMethod,OrderItems,subTotal,PaymentIntentId);
            await unitOfWork.Repository<Order>().AddAsync(order);
            //6. Save to database [TODO]
            var result =await unitOfWork.CompleteAsync();
            if (result <= 0)
                return null;
            return order; 
        }

      

        public async Task<Order?> GetOrderByIdAsync(int OrderId, string BuyerEmail)
        {
            var spec=new OrderLoadingSpec(OrderId, BuyerEmail);
            var order=await unitOfWork.Repository<Order>().GetEntitySpec(spec);
            if (order == null) return null;
            return order;
        }

        public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string BuyerEmail,string? sort)
        {
            var spec = new OrderLoadingSpec(BuyerEmail,sort);
            var Orders = await unitOfWork.Repository<Order>().GetAllSpec(spec);
            return Orders;

        }
    }
}
