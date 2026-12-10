using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

using Infrastructure.Data;
using Infrastructure.Repositories;
using Core.Interfaces;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // MongoDB client
        services.AddSingleton<IMongoClient>(sp =>
        {
            var connectionString =
                configuration.GetConnectionString("MongoDb");

            return new MongoClient(connectionString);
        });

        // Database context
        services.AddDbContext<BrunoContext>((serviceProvider, options) =>
        {
            var mongoClient =
                serviceProvider.GetRequiredService<IMongoClient>();

            options.UseMongoDB(mongoClient, "BrunoDb");
        });

        // Generic repository
        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        return services;
    }
}




