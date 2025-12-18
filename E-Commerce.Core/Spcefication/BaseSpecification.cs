using E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; set; } = null;
        public List<Expression<Func<T, object>>> Includes { get ; set ; }=new List<Expression<Func<T, object>>>();
    
        public Expression<Func<T, object>> OrderBy { get ; set ; }
        public Expression<Func<T, object>> OrderByDesc { get ; set ; }
        public int Skip { get ; set ; }
        public int Take { get ; set ; }
        public bool IsEnablePagination { get ; set ; }
      //  public List<Expression<Func<T, object>>> ThenInclude { get ; set ; }=new List<Expression<Func<T, object>>>();

        public BaseSpecification()
        {
            // all EX 
        }
        public BaseSpecification(Expression<Func<T, bool>> CriteriaExpression)
        {
            Criteria= CriteriaExpression;
        }

        //public void AddThenInclude(Expression<Func<T, object>> ThenIncludeExpression)
        //{
        //    ThenInclude.Add(ThenIncludeExpression);
        //}
        public void AddOrderBy(Expression<Func<T, object>> OrderByExpression)
        {
            OrderBy= OrderByExpression;
        }
        public void AddOrderByDesc(Expression<Func<T, object>> OrderByDescExpression)
        {
            OrderByDesc = OrderByDescExpression;
        }

        public void ApplyPagination(int skip,int take)
        {
            IsEnablePagination = true;
            Skip=skip;
            Take=take;
        }
    }
}
