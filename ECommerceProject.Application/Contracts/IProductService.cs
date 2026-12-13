using ECommerce.Application.Common;
using ECommerceProject.Application.Common;
using ECommerceProject.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct =default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);


    }
}
