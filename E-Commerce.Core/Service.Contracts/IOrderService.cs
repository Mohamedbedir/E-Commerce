using E_Commerce.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IOrderService
    {
        Task<Order?> CreateOrderAsync(string BuyerEmail, string BasketId, int deliveryMethod, Address ShippingAddress);

        Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string BuyerEmail, string? sort);
        Task<Order?> GetOrderByIdAsync(int OrderId, string BuyerEmail);
        //Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodAsync();


    }
}
