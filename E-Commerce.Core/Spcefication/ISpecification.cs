using E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication
{
    public interface ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T,bool>> Criteria { get; set; } //where
        public List<Expression<Func<T,object>>> Includes { get; set; } //include
      //  public List<Expression<Func<T,object>>> ThenInclude { get; set; }  //thenInclude
        public Expression<Func<T, object>> OrderBy { get; set; } //orderby

        public Expression<Func<T, object>> OrderByDesc { get; set; } //thenBy

        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsEnablePagination { get; set; }


    }
}
