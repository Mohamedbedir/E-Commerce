using E_Commerce.Core;
using E_Commerce.Core.Entities;
using E_Commerce.Core.Repository.Contracts;
using E_Commerce.Repository.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext dbContext;
        private Hashtable _Repository;

        public UnitOfWork(StoreDbContext dbContext)
        {
            this.dbContext = dbContext;
            _Repository = new Hashtable();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var Tkey=typeof(TEntity).Name;
            if(!_Repository.ContainsKey(Tkey))
            {
                var repo=new GenericRepository<TEntity>(dbContext);
                _Repository.Add(Tkey, repo);
            }
            return _Repository[Tkey] as GenericRepository<TEntity>;
        }

        public async Task<int> CompleteAsync()
        {
           return await dbContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await dbContext.DisposeAsync();
        }

       
    }
}
