using E_Commerce.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.DeliveryMethodSpec
{
    public class DeliveryMethodSpec:BaseSpecification<DeliveryMethod>
    {
        public DeliveryMethodSpec(string? search,string? sort):base(
            D=>
            (string.IsNullOrEmpty(search)|| D.ShortName.ToLower().Contains(search.ToLower()))
            // True || ....             False || (F or T)
            )
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "ShortNameAsc":
                        AddOrderBy(d=>d.ShortName);
                        break;
                    case "ShortNameDesc":
                        AddOrderByDesc(d => d.ShortName);
                        break;
                    case "CostAsc":
                        AddOrderBy(d => d.Cost);
                        break;
                    case "CostDesc":
                        AddOrderByDesc(d => d.Cost);
                        break;
                    default:
                        AddOrderByDesc(d => d.Id); 
                        break;
                }

            }
            else
            {
                AddOrderBy(d => d.Id);
            }
        }
    }
}
