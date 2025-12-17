using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Api.Domain.Configurations;


namespace Api.Infrastructure.Data.Extensions;


public static class MigrationsExtension
{
    public static void AddMigrations(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = ApiConfiguration.GetDataBaseSettings(configuration);

        services.AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddSqlServer()
                .WithGlobalConnectionString(settings.ConnectionString)
                .ScanIn(typeof(MigrationsExtension).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole());
    }


    public static void AddMigrationsRunner(this IServiceProvider provider, string[] args)
    {
        if (args.Length < 1)
        {
            return;
        }

        using var scope = provider.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

        if (args.Length > 1 && args[0] == "down")
        {
            runner.MigrateDown(long.Parse(args[1]));
        }

        if (args[0] == "up")
        {
            runner.MigrateUp();
        }
    }
}
