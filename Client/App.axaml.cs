using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.Shared;
using Client.ViewModels;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Client;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();

        collection.AddLogging();
        collection.AddAutoMapper(config =>
        {
            config.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODMwMzg0MDAwIiwiaWF0IjoiMTc5NjI4NTQ5OCIsImFjY291bnRfaWQiOiIwMWEyM2FmMWI0YzA3NTllOWRhY2QwMTFkOTVhMzZhZCIsImN1c3RvbWVyX2lkIjoiMDFhMjNhZjFiNGMwNzU5ZTlkYWNkMDExZDk1YTM2YWQiLCJzdWJfaWQiOiItIiwiZWRpdGlvbiI6IjAiLCJ0eXBlIjoiMiIsInRlcm1fZW5kIjoiMTgyNzc5MjAwMCJ9.aGU7c7KgbjMldCGoSU1a2PL3h0fPSK0PQLLY-wWndGlrmLXgrTdkorRwTpwuE9PJDXHtaFXpT81IDEO7UpfAqCLDf_vCpGH6mHWdZiH33vGH4F3OG6ruoO53L1iNnJ_leJLb-P5K4BI8B0P2oAc1J0tQjPTRn_GKAMzLF1GHX2ofuQWjEFXTmZMrSLPvQtQEVnYOgwulCjTyCK8I-wclt4uUDgp7Y4dJ-1DdUo_gG0_tGHyX1SgXCNjWXyX4d8ZJsjCxlAjKh0fkV9z-TFRNc4XSf7ZcrevAod0fb90vZw454rVcvw2GKvq3uCyShkoxPKbHBjtwmeIe-uZKd8lGNw";
            config.AddProfile<MappingProfiles>();
        });

        // Här ska vi hämta anslutningssträngen och skicka den till BrunoDbContext
        // 1. Skapa en dotnet applicationbuilder instans
        var builder = Host.CreateApplicationBuilder();
        // 2. Lägg till stöd för UserSecrets
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        // 3. Hämta anslutningssträngen😁
        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        // 4. Lägg till vårt BrunoDbContext som en singleton
        collection.AddDbContext<BrunoDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        });

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();

        var context = serviceProvider.GetRequiredService<BrunoDbContext>();

        try
        {
            context.Database.Migrate();
            SeedData.AddData(context);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }


        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = vm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}

