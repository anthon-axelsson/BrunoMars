using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Client.Helpers;
using Infrastructure.Data;
using Core.Entities;
using System.Collections.Generic;
using System;

var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["ConnectionStrings:MongoDb"] = "mongodb://localhost:27017"
    })
    .Build();

var services = new ServiceCollection();
services.AddServices(configuration);

var serviceProvider = services.BuildServiceProvider();

using var scope = serviceProvider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<BrunoContext>();

var testCustomer = new Customers
{
    FirstName = "Anna",
    LastName = "Svensson"
};

context.Customers.Add(testCustomer);
await context.SaveChangesAsync();

Console.WriteLine("Saved customer to MongoDB!");

