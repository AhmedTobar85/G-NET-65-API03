using ECommerce.Application.Common;
using ECommerceProject.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpec:BaseSpecification<Product,int>
    {
        public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams) :
            base(p =>(!queryParams.brandId.HasValue || p.BrandId== queryParams.brandId.Value)
            &&(!queryParams.typeId.HasValue|| p.TypeId== queryParams.typeId.Value)
            &&(string.IsNullOrWhiteSpace(queryParams.SearchValue)||p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

            switch(queryParams.Sort)  
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDes:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;
                    
            }

            ApplyPagination(queryParams.PageSize, queryParams.PageSize);
        }
        public ProductWithTypeAndBrandSpec(int id):base(x=>x.Id == id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
