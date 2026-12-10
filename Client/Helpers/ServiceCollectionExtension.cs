using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Infrastructure.Data;


var serviceCollection = new ServiceCollection();
serviceCollection.AddSingleton<IMongoClient>(
    new MongoClient("mongodb://localhost:27017")
);

serviceCollection.AddDbContext<BrunoContext>((serviceProvider, options) =>
{
    var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
    options.UseMongoDB(mongoClient, "BrunoDb");
});

using var app = serviceCollection.BuildServiceProvider();
using var scope = app.CreateScope();


