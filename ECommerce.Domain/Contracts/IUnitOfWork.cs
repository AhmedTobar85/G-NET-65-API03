using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Contracts
{
    public interface IUnitOfWork
    {
        IRepository<Product,int> Products { get; }
        IRepository<ProductBrand,int> Brands { get; }
        IRepository<ProductType,int> Types { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
