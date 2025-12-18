using E_Commerce.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IDeliveryMethodService
    {
        Task<IReadOnlyList<DeliveryMethod>> GetAllDeliveryMethodsService(string? search,string? sort);
        Task<DeliveryMethod?> GetDeliveryMethodService(int id);
        Task CreateDeliveryMethodService(DeliveryMethod deliveryMethod);
        Task UpdateDeliveryMethodService(DeliveryMethod deliveryMethod);
        Task<bool> DeleteDeliveryMethodService(int id);
    }
}
