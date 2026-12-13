using ECommerce.Application.Common;
using ECommerceProject.Application.Common;
using ECommerceProject.Application.Common.Settings;
using ECommerceProject.Application.Contracts;
using ECommerceProject.Application.DTOs.Products;
using ECommerceProject.Application.Mapping;
using ECommerceProject.Application.Specifications;
using ECommerceProject.Domain.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Services
{
    internal class ProductService(IUnitOfWork unitOfWork,IOptions<UrlSettings> ulrOptions) : IProductService
    {
        private readonly string _baseUrl = ulrOptions.Value.BaseUrl;
        public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams , CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);
            var products = await unitOfWork.Products.GetAllAsync(spec, ct);
          
            return Result<IReadOnlyList<ProductDto>>.Ok(products.ToProductDto(_baseUrl));

        }
        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            if (id <= 0)
                return Error.Validation("Product.InvalidId", "Product ID must be greater than zero.");
            var product = await unitOfWork.Products.GetByIdAsync(spec, ct);
            if (product is null)
                return Error.NotFound("Product.NotFound", $"Product with id {id} is not found.");
            return product.ToProductDto(_baseUrl);
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.Brands.GetAllAsync(ct);
            return Result<IReadOnlyList<BrandDto>>.Ok( brands.ToBrandDto());
        }

    
        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.Types.GetAllAsync(ct);
            return Result<IReadOnlyList<TypeDto>>.Ok(types.ToTypeDto());
        }

        
    }
}
