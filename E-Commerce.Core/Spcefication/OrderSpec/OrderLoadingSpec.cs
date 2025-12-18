using E_Commerce.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.OrderSpec
{
    public class OrderLoadingSpec : BaseSpecification<Order>
    {
        public OrderLoadingSpec(string buyerEmail,string? sort):base(o=>o.BuyerEmail==buyerEmail)
        {
            Includes.Add(d => d.DeliveryMethod);
            Includes.Add(i=>i.Items);

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "OrderDateAsc":
                        AddOrderBy(d=>d.Status); break;
                    case "SubTotalAsc":
                        AddOrderBy(d=>d.SubTotal); break;
                    case "SubTotalDesc":
                        AddOrderByDesc(d => d.SubTotal); break;
                    default: AddOrderByDesc(d => d.OrderDate); break;
                }
            }
            else {
                AddOrderByDesc(d => d.OrderDate);
            }
        }

        public OrderLoadingSpec(int orderId, string buyerEmail)
            :base(o=>o.Id==orderId && o.BuyerEmail==buyerEmail) 
        {
           Includes.Add(o=>o.DeliveryMethod);
           Includes.Add(o => o.Items);
        
        }
  
    }
}
