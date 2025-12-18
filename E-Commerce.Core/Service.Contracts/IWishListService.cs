using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IWishListService
    {
        Task<WishList?> GetWishListByEmailAsync(string email);
        Task AddWishListService(WishList wishList);
        Task AddProductToWishListService(int wishId,int productId);
        Task RemoveProductToWishListService(int wishId, int productId);
    }
}
