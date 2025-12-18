using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Spcefication.EntityQueryPrams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IProductService
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<IReadOnlyList<Product>> GetAllProductsAsync(ProductQueryPrams queryPrams);
        Task<int> GetCountAsync(ProductQueryPrams queryPrams);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int id);
    }
}
