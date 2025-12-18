using E_Commerce.Core.Entities.Cart;
using E_Commerce.Core.Repository.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly IDatabase _database;

        public CartRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<bool> DeleteCartAsync(string id)
        {
           return await _database.KeyDeleteAsync(id);
        }

        public async Task<CustomerCart?> GetCartByIdAsync(string id)
        {
            var cart= await _database.StringGetAsync(id); //بتيجي جيسوت
            var customer=cart.IsNullOrEmpty? null :JsonSerializer.Deserialize<CustomerCart?>(cart);
            if (customer == null)
                return null;
            customer.TotalAmount = customer.Items.Sum(item => item.Quantity);
            return customer;
        }

        public async Task<CustomerCart?> UpdateCartAsync(CustomerCart cart)
        {
           var CreatedOrUpdated=await _database.StringSetAsync(cart.Id,JsonSerializer.Serialize(cart),TimeSpan.FromDays(30));
           if(!CreatedOrUpdated)
           {
                return null;
           }

           var Customercart=await GetCartByIdAsync(cart.Id);
           Customercart.TotalAmount=Customercart.Items.Sum(item => item.Quantity);


            return Customercart;

        }
    }
}
