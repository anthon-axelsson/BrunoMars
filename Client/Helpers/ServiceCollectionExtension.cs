using System;
using Client.Enums;
using Client.Factories;
using Client.Interfaces;
using Client.ViewModels;
using Client.Views;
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

        services.AddSingleton<IPageViewFactory, PageViewFactory>();

        services.AddSingleton<MainWindowViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<CustomersViewModel>();
        services.AddTransient<VehiclesViewModel>();
        
        
        services.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Customers => c.GetRequiredService<CustomersViewModel>(),
            PageViewsEnum.Vehicles => c.GetRequiredService<VehiclesViewModel>(),
            _ => throw new InvalidOperationException()
            
        });

        // Generic repository
        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        return services;
    }
}




