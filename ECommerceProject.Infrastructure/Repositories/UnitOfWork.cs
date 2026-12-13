using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities.Products;
using ECommerceProject.Infrastructure.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private IRepository<Product, int>? _products;
        private IRepository<ProductBrand, int>?_brands;
        private IRepository<ProductType, int>? _types;
        public IRepository<Product, int> Products => _products ??= new Repository<Product,int>(dbContext);
        public IRepository<ProductBrand, int> Brands => _brands ??= new Repository<ProductBrand, int>(dbContext);
        public IRepository<ProductType, int> Types => _types ??= new Repository<ProductType, int>(dbContext);
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await dbContext.SaveChangesAsync(ct);
    }
}
