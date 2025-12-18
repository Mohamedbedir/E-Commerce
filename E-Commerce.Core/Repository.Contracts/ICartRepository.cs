using E_Commerce.Core.Entities.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Repository.Contracts
{
    public interface ICartRepository
    {
        Task<CustomerCart?> GetCartByIdAsync(string id);
        Task<CustomerCart?> UpdateCartAsync(CustomerCart cart);
        Task<bool> DeleteCartAsync(string id);
       
    }
}
