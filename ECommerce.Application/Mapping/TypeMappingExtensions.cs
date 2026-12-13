using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Mapping
{
    internal static class TypeMappingExtensions
    {
        public static TypeDto ToTypeDto(this ProductType type)=> new()
         {
             Id = type.Id,
             Name = type.Name
         };
        public static IReadOnlyList<TypeDto> ToTypeDto(this IEnumerable<ProductType> types)
            => types.Select(pt => pt.ToTypeDto()).ToList();


    }
}
