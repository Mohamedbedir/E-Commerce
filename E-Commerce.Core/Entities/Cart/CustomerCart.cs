using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Entities.Cart
{
    public class CustomerCart
    {
        public string Id { get; set; }
        public List<CartItem> Items { get; set; }
        public int TotalAmount {  get; set; } 
        public CustomerCart(string id) {
        
            Id = id;
            Items = new List<CartItem>();
        }
    }
}
