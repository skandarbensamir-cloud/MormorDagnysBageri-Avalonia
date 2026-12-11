using Core.Interfaces;
using Infrastructure.Repositories;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.ViewModels;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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
        
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());
        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        collection.AddDbContext<BakeryDbContext>(options =>
        options.UseNpgsql(connectionString), ServiceLifetime.Transient);
        
        collection.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        collection.AddTransient<IRawMaterialRepository, RawMaterialRepository>();
        collection.AddTransient<RawMaterialViewModel>();
        collection.AddTransient<SupplierViewModel>();
        collection.AddSingleton<MainViewModel>();

        var serviceProvider = collection.BuildServiceProvider();
        var context = serviceProvider.GetRequiredService<BakeryDbContext>();
        context.Database.Migrate();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>(),
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}