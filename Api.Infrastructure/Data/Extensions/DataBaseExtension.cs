using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using Api.Domain.Configurations;
using Api.Domain.Configurations.Settings;


namespace Api.Infrastructure.Data.Extensions;


public static class DataBaseExtension
{
    public static void AddDataBase(
        this IServiceCollection services, IConfiguration configuration)
    {
        var settings = ApiConfiguration.GetDataBaseSettings(configuration);

        services.Configure<DataBaseSettings>(
            configuration.GetSection(ApiConfiguration.DataBaseSettingsKey));

        services.AddSingleton(_ =>
        {
            var configuration = new Configuration();
            configuration.DataBaseIntegration(db =>
            {
                db.ConnectionString = settings.ConnectionString;
                db.Dialect<MsSql2012Dialect>();
                db.Driver<MicrosoftDataSqlClientDriver>();
                db.LogSqlInConsole = settings.ShowSql;
                db.LogFormattedSql = settings.FormatSql;
                db.Timeout = (byte)settings.CommandTimeout;
                db.BatchSize = settings.BatchSize;
            });
            configuration.AddAssembly(typeof(DataBaseExtension).Assembly);

            return configuration.BuildSessionFactory();
        });

        services.AddScoped(provider =>
        {
            var sessionFactory = provider.GetRequiredService<ISessionFactory>();
            return sessionFactory.OpenSession();
        });
    }
}
