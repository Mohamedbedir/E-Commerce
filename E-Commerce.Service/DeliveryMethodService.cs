using E_Commerce.Core;
using E_Commerce.Core.Entities.Order_Aggregate;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.DeliveryMethodSpec;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class DeliveryMethodService : IDeliveryMethodService
    {
        private readonly IUnitOfWork unitOfWork;

        public DeliveryMethodService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task CreateDeliveryMethodService(DeliveryMethod deliveryMethod)
        {
            await unitOfWork.Repository<DeliveryMethod>().AddAsync(deliveryMethod);
            await unitOfWork.CompleteAsync();
        }

        public async Task<bool> DeleteDeliveryMethodService(int id)
        {
            var Method = await unitOfWork.Repository<DeliveryMethod>().GetEntityByIdAsync(id);
            if (Method == null)
            {
                return false;
            }
            unitOfWork.Repository<DeliveryMethod>().DeleteAsync(Method);
            await unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetAllDeliveryMethodsService(string? search, string? sort)
        {
            var spec=new DeliveryMethodSpec(search, sort);
            var Methods=await unitOfWork.Repository<DeliveryMethod>().GetAllSpec(spec);
            return Methods;
        }

        public async Task<DeliveryMethod?> GetDeliveryMethodService(int id)
        {
            var Method=await unitOfWork.Repository<DeliveryMethod>().GetEntityByIdAsync(id);
            if (Method == null)
                return null;
            return Method;
        }

        public async Task UpdateDeliveryMethodService(DeliveryMethod deliveryMethod)
        {
            unitOfWork.Repository<DeliveryMethod>().UpdateAsync(deliveryMethod);
            await unitOfWork.CompleteAsync();
        }
    }
}
