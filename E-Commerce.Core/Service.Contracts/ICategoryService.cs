using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<ProductCategory>> GetAllCategories(string? search, string? sort);
        Task<ProductCategory?> GetCategoryById(int id);
        Task AddCategory(ProductCategory category);
        Task UpdateCategory(ProductCategory category);

        Task<bool> DeleteCategory(int id);
    }
}
