using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common
{
    public class ProductQueryParams
    {
       public int? brandId { get; set; }
       public int? typeId { get; set; }
       public string? SearchValue { get; set; }
       public ProductSortingOptions Sort { get; set; }
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        private int pageSize = DefaultPageSize;

        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? DefaultPageSize : value);

        }

    }
}
