using E_Commerce.Core.Entities;
using E_Commerce.Core.Spcefication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Repository.Contracts
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetEntityByIdAsync(int Id);
        Task<IReadOnlyList<T>> GetAll();
        Task<T?> GetEntitySpec(ISpecification<T> spec);
        Task<IReadOnlyList<T>> GetAllSpec(ISpecification<T> spec);
        Task<int> GetCountAsync(ISpecification<T> spec);
        Task AddAsync(T entity);
        void UpdateAsync(T entity);
        void DeleteAsync(T entity);
    }
}
