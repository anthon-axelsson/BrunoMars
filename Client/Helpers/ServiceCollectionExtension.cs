using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Infrastructure.Data;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IMongoClient>(
            new MongoClient("mongodb://localhost:27017")
        );

        serviceCollection.AddDbContext<BrunoContext>((serviceProvider, options) =>
        {
            var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
            options.UseMongoDB(mongoClient, "BrunoDb");
        });
    }
}




