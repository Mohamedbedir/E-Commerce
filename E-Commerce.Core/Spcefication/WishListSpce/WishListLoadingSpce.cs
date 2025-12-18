using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.WishListSpce
{
    public class WishListLoadingSpce : BaseSpecification<WishList>
    {

        public WishListLoadingSpce(string email) : base(c => c.Email == email)
        {
            Includes.Add(c => c.products);
            // ThenInclude.Add(c => c.products.Select(b=>b.Brand));
        }

        public WishListLoadingSpce(int id) : base(c => c.Id == id)
        {
            Includes.Add(c => c.products);
            // ThenInclude.Add(c => c.products.Select(b=>b.Brand));
        }

        //public WishListLoadingSpce(string? search,string? sort):base(
        //    c=>
        //    (string.IsNullOrEmpty(search) || c.Name.ToLower().Contains( search) )


        //    ) 
        //{
        //  if(!string.IsNullOrEmpty(sort))
        //  {
        //        switch(sort)
        //        {
        //            case "NameAsc":
        //                AddOrderBy(c=>c.Name); break;
        //            case "NameDsc":
        //                AddOrderByDesc(c=>c.Name); break;
        //            default:
        //                AddOrderByDesc(c => c.Id); break;
        //        }
        //  }
        //  else
        //  {
        //        AddOrderBy(c => c.Id);
        //  }

        //}
    }
}
