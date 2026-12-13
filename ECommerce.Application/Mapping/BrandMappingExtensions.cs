using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Mapping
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
