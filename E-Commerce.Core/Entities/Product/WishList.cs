using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Entities.Product
{
    public class WishList:BaseEntity
    {
        public string Email { get; set; }

        public ICollection<Product> products { get; set; } = new HashSet<Product>();
        //public int ProductId {  get; set; }
        //public Product Product { get; set; }

        public DateTime CreatedAt { get; set; }=DateTime.Now;
    }
}
