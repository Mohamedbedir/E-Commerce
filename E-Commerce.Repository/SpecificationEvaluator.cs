using E_Commerce.Core.Entities;
using E_Commerce.Core.Spcefication;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Repository
{
    internal static class SpecificationEvaluator<TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQueryDb,ISpecification<TEntity> specification)
        {
            var query = inputQueryDb; //DbContext.Set<T>()
            if (specification.Criteria is not null) 
            {
                query = query.Where(specification.Criteria);
            }

            if (specification.OrderBy is not null)
            {
                query=query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDesc is not null)
            {
                query = query.OrderByDescending(specification.OrderByDesc);
            }
            if(specification.IsEnablePagination)
            {
                query=query.Skip(specification.Skip).Take(specification.Take);
            }

            query = specification.Includes.Aggregate(query, (qurrentQuery, includesExpression) => qurrentQuery.Include(includesExpression));

            //if (specification.ThenInclude != null)
            //{
            //    query = query.Include
            //}
            // Apply ThenIncludes (nested related entities)
            //foreach (var thenInclude in specification.ThenInclude)
            //{
            //    query = query.(thenInclude);
            //}

            return query;

        }
    }
}
