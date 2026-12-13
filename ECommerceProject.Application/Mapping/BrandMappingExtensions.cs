using ECommerceProject.Application.DTOs.Products;
using ECommerceProject.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Mapping
{
    internal static class BrandMappingExtensions
    {
        public static BrandDto ToBrandDto(this ProductBrand brand) => new()
          {
                Id = brand.Id,
                Name = brand.Name
          };

        public static IReadOnlyList<BrandDto> ToBrandDto(this IEnumerable<ProductBrand> brands)
            => brands.Select(b => b.ToBrandDto()).ToList();

    }
}
