using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.WishListSpce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class WishListService : IWishListService
    {
        private readonly IUnitOfWork unitOfWork;

        public WishListService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task AddProductToWishListService(int wishId, int productId)
        {
            var spec = new WishListLoadingSpce(wishId);
            var wishList = await unitOfWork.Repository<WishList>().GetEntitySpec(spec);
            var Product=await unitOfWork.Repository<Product>().GetEntityByIdAsync(productId);
            if(wishList ==null || Product == null)
            {
                throw new Exception("WishList or Product Not Found");
            }

            if(!wishList.products.Contains(Product))
            {
                wishList.products.Add(Product);
                await unitOfWork.CompleteAsync();
            }
        }

        public async Task AddWishListService(WishList wishList)
        {
            await unitOfWork.Repository<WishList>().AddAsync(wishList);
            await unitOfWork.CompleteAsync();
        }

        public async Task<WishList?> GetWishListByEmailAsync(string email)
        {
            var spec=new WishListLoadingSpce(email);
            var wish = await unitOfWork.Repository<WishList>().GetEntitySpec(spec);
            if (wish is null)
            {
                return null;
            }
            return wish;
        }

        public async Task RemoveProductToWishListService(int wishId, int productId)
        {
            var spec = new WishListLoadingSpce(wishId);
            var wishList = await unitOfWork.Repository<WishList>().GetEntitySpec(spec);
            var Product = await unitOfWork.Repository<Product>().GetEntityByIdAsync(productId);
            if (wishList == null || Product == null)
            {
                throw new Exception("WishList or Product Not Found");
            }

            if (wishList.products.Contains(Product))
            {
                wishList.products.Remove(Product);
                await unitOfWork.CompleteAsync();
            }
        }
    }
}
