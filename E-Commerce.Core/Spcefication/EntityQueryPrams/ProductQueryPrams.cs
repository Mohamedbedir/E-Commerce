using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.EntityQueryPrams
{
    public class ProductQueryPrams
    {
		private int pageSize=10;

		public int PageSize
		{
			get { return pageSize; }
			set { pageSize = value>10? 10:value; }
		}

		public int PageIndex { get; set; } = 1;

		private string? search;

		public string? Search
		{
			get { return search; }
			set { search = value?.ToLower(); }
		}

		public string? Sort { get; set; }
		public int? BrandId { get; set;}
        public int? CategoryId { get; set; }



    }
}
