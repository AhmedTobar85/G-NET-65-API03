using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Domain.Contracts
{
    public interface IDataSeeder
    {
        Task SeedDataAsync(CancellationToken ct = default);
    }
}
