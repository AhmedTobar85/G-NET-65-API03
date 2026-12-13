using ECommerceProject.Application.DTOs.Products;
using ECommerceProject.Domain.Entities.Products;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Mapping
{
    internal static class ProductMappingExtensions
    {
        public static ProductDto ToProductDto(this Product product , string baseUrl)
        {
            var pictureUrl =string.IsNullOrWhiteSpace(product.PictureUrl)? 
                string.Empty:$"{baseUrl.TrimEnd('/')}/Files/{product.PictureUrl.TrimStart('/')}";

            return new()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                PictureUrl = pictureUrl,
                ProductBrand = product.ProductBrand?.Name ?? string.Empty,
                ProductType = product.ProductType?.Name ?? string.Empty,
            };

        }

        public static IReadOnlyList<ProductDto> ToProductDto(this IEnumerable<Product> products, string baseUrl)
            => products.Select(p => p.ToProductDto(baseUrl)).ToList();

    }
}
