using E_Commerce.Core.Entities;
using E_Commerce.Core.Repository.Contracts;
using E_Commerce.Core.Spcefication;
using E_Commerce.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreDbContext dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(T entity)
        {
            await dbContext.Set<T>().AddAsync(entity);
        }

        public void DeleteAsync(T entity)
        {
            dbContext.Set<T>().Remove(entity);
        }

        public async Task<IReadOnlyList<T>> GetAll()
        {
            return await dbContext.Set<T>().ToListAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllSpec(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>.GetQuery(dbContext.Set<T>(),spec).ToListAsync();
        }

        public async Task<int> GetCountAsync(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>.GetQuery(dbContext.Set<T>(), spec).CountAsync();
        }

        public async Task<T?> GetEntityByIdAsync(int Id)
        {
            return await dbContext.Set<T>().FindAsync(Id);
        }

        public async Task<T?> GetEntitySpec(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>.GetQuery(dbContext.Set<T>(), spec).FirstOrDefaultAsync();
        }

        public void UpdateAsync(T entity)
        {
            dbContext.Set<T>().Update(entity);
        }
    }
}
