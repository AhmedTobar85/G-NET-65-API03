
using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities.Common;
using ECommerceProject.Domain.Entities.Products;
using ECommerceProject.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerceProject.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if(pendingMigrations?.Any()??false)
                {
                    await dbContext.Database.MigrateAsync(ct);
                }
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeeding");
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);
                var rowsAffected = await dbContext.SaveChangesAsync(ct);
                if (rowsAffected > 0)
                    logger.LogInformation("{Rows} rows added during catalog seeding.", rowsAffected);
                else
                    logger.LogInformation("Catalog database is already seeded.");



            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the catalog database.");
            }

        }

        private async Task SeedIfEmptyAsync<TEntity, TKey>(
            string rootPath,
            string fileName,
            CancellationToken ct = default) where TEntity:BaseEntity<TKey>
           {
            if (await dbContext.Set<TEntity>().AnyAsync())
            {
                logger.LogInformation("Table {TableName} already has data.", typeof(TEntity).Name);
                return;
            }

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                logger.LogWarning("File {FileName} is Not Found", fileName);
                return;

            }
          await  using var fileStream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            var items = await JsonSerializer.DeserializeAsync<List<TEntity>>(fileStream, options, ct);
            if (items?.Any() ?? false)
            {
                await dbContext.AddRangeAsync(items, ct);
            }

        }


    }
}
