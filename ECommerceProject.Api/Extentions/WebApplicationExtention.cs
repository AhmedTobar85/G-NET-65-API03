using ECommerceProject.Domain.Contracts;

namespace ECommerceProject.Api.Extentions
{
    public static class WebApplicationExtention
    {
        public static async Task< WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            var scope = app.Services.CreateAsyncScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("catalog");
            await seeder.SeedDataAsync();
            return app;

        }
    }
}
