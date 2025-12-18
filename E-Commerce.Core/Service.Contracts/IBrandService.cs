using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IBrandService
    {
        Task<ProductBrand?> GetBrandByIdAsync(int id);
        Task<IReadOnlyList<ProductBrand>> GetAllBrandsAsync(string? search,string? sort);
        Task AddBrandAsync(ProductBrand brand);
        Task UpdateBrandAsync(ProductBrand brand);
        Task<bool> DeleteBrandAsync(int id);
    }
}
