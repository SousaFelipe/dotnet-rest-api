using Microsoft.Extensions.Configuration;
using Api.Domain.Configurations.Settings;


namespace Api.Domain.Configurations;


public static class ApiConfiguration
{
    public static readonly string DataBaseSettingsKey = "DataBaseSettings";
    public static readonly string JwtSettingsKey = "JwtSettings";


    public static DataBaseSettings GetDataBaseSettings(IConfiguration configuration)
    {
        var section = configuration.GetSection(DataBaseSettingsKey);
        var settings = section.Get<DataBaseSettings>()
            ?? throw new Exception("❌ As configurações do banco de dados não foram encontradas.");
        return settings;
    }


    public static JwtSettings GetJwtSettings(IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtSettingsKey);
        var settings = section.Get<JwtSettings>()
            ?? throw new Exception("❌ As configurações do token JWT não foram encontradas.");
        return settings;
    }
}
